using BeestjeOpJeFeestje.Models;
using Database_Layer;
using Database_Layer.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.Net;

namespace BeestjeOpJeFeestje.Controllers
{
    public class BookingController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly BeestjeOpJeFeestjeContext _context;

        public BookingController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, BeestjeOpJeFeestjeContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Booking(DateTime date, int step = 1, List<int>? selectedBeestjes = null, string? name = null, string? email = null, string? phoneNumber = null, string? address = null)
        {

            if (date < DateTime.Today)
            {
                ModelState.AddModelError("Date", "Je kunt geen datum in het verleden kiezen.");
                return View("Home", new BookingViewModel { Date = date });
            }

            // Alle beestjes ophalen
            var alleBeestjes = await _context.Beestjes.ToListAsync();

            // Haal geboekte beestjes op voor de gekozen datum
            var geboekteBeestjeIds = await _context.BookingBeestjes
                .Where(bb => _context.Bookings.Any(b => b.Id == bb.BookingId && b.BookingDate == date))
                .Select(bb => bb.BeestjeId)
                .ToListAsync();

            // Haal alle boekingen voor de gekozen datum
            var geboekteBeestjesOpDatum = await _context.Bookings
                .Where(b => b.BookingDate == date)
                .SelectMany(b => b.BookingBeestjes)
                .Select(bb => bb.BeestjeId)
                .ToListAsync();

            // Filter beschikbare beestjes (die niet geboekt zijn voor de opgegeven datum)
            var beschikbareBeestjes = alleBeestjes
                .Where(b => !geboekteBeestjesOpDatum.Contains(b.Id))  // Alleen beestjes die niet geboekt zijn voor deze datum
                .Select(b => new BeestjesViewModel
                {
                    Id = b.Id,
                    Naam = b.Naam,
                    Type = b.Type,
                    Prijs = b.Prijs,
                    Afbeelding = b.Afbeelding
                })
                .ToList();


            // Haal de details op van de geselecteerde beestjes
            var selectedBeestjesDetails = new List<BeestjesViewModel>();
            decimal totalPrice = 0;

            if (selectedBeestjes != null)
            {
                selectedBeestjesDetails = beschikbareBeestjes
                    .Where(b => selectedBeestjes.Contains(b.Id))
                    .ToList();

                totalPrice = selectedBeestjesDetails.Sum(b => b.Prijs);
            }

            // Pas dit toe bij stap 3
            if (step == 3 && selectedBeestjes != null)
            {
                selectedBeestjesDetails = beschikbareBeestjes
                    .Where(b => selectedBeestjes.Contains(b.Id))
                    .ToList();
            }

            var model = new BookingViewModel
            {
                Step = step,
                Date = date,
                BeschikbareBeestjes = beschikbareBeestjes,
                SelectedBeestjes = selectedBeestjes ?? new List<int>(),
                SelectedBeestjesDetails = selectedBeestjesDetails,
                TotalPrice = totalPrice, 
                Name = name,             
                Email = email,           
                PhoneNumber = phoneNumber, 
                Address = address        
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmBooking(BookingViewModel model)
        {
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState)
                {
                    foreach (var subError in error.Value.Errors)
                    {
                        Console.WriteLine($"Fout in {error.Key}: {subError.ErrorMessage}");
                    }
                }
                return RedirectToAction("Booking", new { step = 2, date = model.Date });
            }

            if (model.SelectedBeestjes != null && model.SelectedBeestjes.Any())
            {
                model.SelectedBeestjesDetails = _context.Beestjes
                    .Where(b => model.SelectedBeestjes.Contains(b.Id))
                    .Select(b => new BeestjesViewModel
                    {
                        Id = b.Id,
                        Naam = b.Naam,
                        Type = b.Type,
                        Prijs = b.Prijs,
                        Afbeelding = b.Afbeelding
                    })
                    .ToList();
            }

            ApplicationUser? user = null;

            if (!string.IsNullOrWhiteSpace(model.Email))
            {
                user = await _userManager.FindByEmailAsync(model.Email);
            }

            string generatedPassword = "";

            if (user == null)
            {
                if (string.IsNullOrWhiteSpace(model.Email))
                {
                    ModelState.AddModelError("Email", "E-mail is verplicht voor een boeking.");
                    return RedirectToAction("Booking", new { step = 2, date = model.Date });
                }

                generatedPassword = Guid.NewGuid().ToString().Substring(0, 8); //Simpel wachtwoord

                user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    Address = model.Address,
                    Name = model.Name
                };

                var result = await _userManager.CreateAsync(user, generatedPassword);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                    return RedirectToAction("Booking", new { step = 2, date = model.Date });
                }

                await _userManager.AddToRoleAsync(user, "Customer");
            }

            // Haal de geselecteerde beestjes op uit de database
            var geselecteerdeBeestjes = _context.Beestjes
                .Where(b => model.SelectedBeestjes.Contains(b.Id))
                .Select(b => new BeestjesViewModel
                {
                    Id = b.Id,
                    Naam = b.Naam,
                    Type = b.Type,
                    Prijs = b.Prijs,
                    Afbeelding = b.Afbeelding
                })
                .ToList();

            // Vul `SelectedBeestjesDetails` met de geconverteerde lijst
            model.SelectedBeestjesDetails = geselecteerdeBeestjes;


            if (!model.SelectedBeestjesDetails.Any())
            {
                ModelState.AddModelError("SelectedBeestjesDetails", "Je moet ten minste één beestje selecteren.");
                return RedirectToAction("Booking", new { step = 2, date = model.Date });
            }

            var booking = new Booking
            {
                BookingDate = model.Date,
                TotalPrice = model.TotalPrice,
                CustomerId = user.Id
            };

            foreach (var beestje in geselecteerdeBeestjes)
            {
                var bookingBeestje = new BookingBeestje
                {
                    BeestjeId = beestje.Id,
                    Booking = booking
                };
                _context.BookingBeestjes.Add(bookingBeestje);
            }

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            //ViewBag.GeneratedPassword = generatedPassword;

            TempData["GeneratedPassword"] = generatedPassword;

            return RedirectToAction("BookingConfirmation");
        }

        [HttpGet]
        public IActionResult BookingConfirmation()
        {
            var generatedPassword = TempData["GeneratedPassword"] as string;

            if (string.IsNullOrEmpty(generatedPassword))
            {
                return RedirectToAction("Index", "Home");
            }

            // We sturen het wachtwoord door naar de view
            ViewBag.GeneratedPassword = generatedPassword;

            return View();
        }

    }
}
