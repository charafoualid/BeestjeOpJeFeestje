using BeestjeOpJeFeestje.Models;
using Business_Layer;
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
        private readonly BookingValidationService _bookingValidationService;
        private readonly DiscountService _discountService;
        private readonly BeestjeOpJeFeestjeContext _context;

        public BookingController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, BeestjeOpJeFeestjeContext context,
            BookingValidationService bookingValidationService, DiscountService discountService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _bookingValidationService = bookingValidationService;
            _discountService = discountService;
        }

        // GET: Read 
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Haal de ingelogde gebruiker op
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account"); // Als de gebruiker niet is ingelogd, doorsturen naar login
            }

            // Haal alle boekingen van de ingelogde gebruiker op
            var userBookings = await _context.Bookings
                .Where(b => b.CustomerId == user.Id)
                .Include(b => b.BookingBeestjes) 
                .ThenInclude(bb => bb.Beestje)   
                .ToListAsync();

            // Vul model
            var bookingList = userBookings.Select(b => new BookingViewModel
            {
                Id = b.Id,
                Date = b.BookingDate,
                TotalPrice = b.TotalPrice,
                SelectedBeestjesDetails = b.BookingBeestjes.Select(bb => new BeestjesViewModel
                {
                    Id = bb.Beestje.Id,
                    Naam = bb.Beestje.Naam,
                    Type = bb.Beestje.Type,
                    Prijs = bb.Beestje.Prijs,
                    Afbeelding = bb.Beestje.Afbeelding
                }).ToList()
            }).ToList();

            return View(bookingList);
        }


        // POST: Delete
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var booking = await _context.Bookings
                .Include(b => b.BookingBeestjes)
                .FirstOrDefaultAsync(b => b.Id == id && b.CustomerId == user.Id);

            if (booking == null) return NotFound();

            _context.BookingBeestjes.RemoveRange(booking.BookingBeestjes); // Eerst gekoppelde beestjes verwijderen
            _context.Bookings.Remove(booking); // Dan de boeking zelf verwijderen

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // GET: Read 
        [HttpGet]
        public async Task<IActionResult> Booking(DateTime date, int step = 1, List<int>? selectedBeestjes = null, string? name = null, string? email = null, string? phoneNumber = null, string? address = null)
        {
            // Check of de gekozen datum niet in het verleden is
            if (date < DateTime.Today)
            {
                ModelState.AddModelError("Date", "Je kunt geen datum in het verleden kiezen.");
                return View("Home", new BookingViewModel { Date = date });
            }

            // Check of een gebruiker al is ingelogd
            var user = await _userManager.GetUserAsync(User);
            bool isLoggedIn = user != null;

            if (user != null)
            {
                // Vul automatisch de gebruikersgegevens in
                name = user.Name;
                email = user.Email;
                phoneNumber = user.PhoneNumber;
                address = user.Address;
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

            // Pas kortingen toe
            decimal discountPercentage = 0;
            List<string> discountDescriptions = new List<string>();

            if (step == 3 && selectedBeestjes != null)
            {
                selectedBeestjesDetails = beschikbareBeestjes
                    .Where(b => selectedBeestjes.Contains(b.Id))
                    .ToList();

                // Maak een tijdelijke boeking aan voor de korting berekening
                var fakeBooking = new Booking
                {
                    BookingDate = date,
                    BookingBeestjes = selectedBeestjesDetails
                        .Select(b => new BookingBeestje { Beestje = new Beestje { Naam = b.Naam, Type = b.Type, Prijs = b.Prijs } })
                        .ToList()
                };

                // Bereken korting
                var discountService = new DiscountService();
                (discountPercentage, discountDescriptions) = discountService.CalculateDiscount(fakeBooking, user);

                totalPrice *= (1 - discountPercentage); // Pas korting toe
            }

            // Vul de model voor de view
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
                Address = address,
                IsUserLoggedIn = isLoggedIn,
                DiscountPercentage = discountPercentage, 
                DiscountDescriptions = discountDescriptions
            };

            return View(model);

        }

        //POST: Create
        [HttpPost]
        public async Task<IActionResult> ConfirmBooking(BookingViewModel model)
        {

            // Maak de geselecteerde beestjes aan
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

            // Haal ingelogde gebruiker op
            var user = await _userManager.GetUserAsync(User);

            if (!string.IsNullOrWhiteSpace(model.Email))
            {
                user = await _userManager.FindByEmailAsync(model.Email);
            }

            string generatedPassword = "";

            // Als de gebruiker niet bestaat, maak een account aan
            if (user == null)
            {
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

            // Bereken de totale prijs (opnieuw)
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

            model.SelectedBeestjesDetails = geselecteerdeBeestjes;

            decimal totalPrice = geselecteerdeBeestjes.Sum(b => b.Prijs); // Optelling totale prijs

            // Maak boeking aan
            var booking = new Booking
            {
                BookingDate = model.Date,
                TotalPrice = totalPrice,  // Hier de berekende totale prijs opslaan
                CustomerId = user.Id
            };

            // Vul de veel-op-veel relatie BookingBeestje
            foreach (var beestje in geselecteerdeBeestjes)
            {
                var bookingBeestje = new BookingBeestje
                {
                    BeestjeId = beestje.Id,
                    Beestje = _context.Beestjes.FirstOrDefault(b => b.Id == beestje.Id), // Handmatig koppelen
                    Booking = booking
                };
                _context.BookingBeestjes.Add(bookingBeestje);
            }

            // Validatieregels
            var validationErrors = _bookingValidationService.ValidateBooking(booking, user);

            if (validationErrors.Any())
            {
                // Voeg validatiefouten toe aan ModelState
                foreach (var error in validationErrors)
                {
                    ModelState.AddModelError("", error);
                }

                // Keer terug naar de vorige stap met foutmeldingen
                return View("Booking", model);
            }

            

            // Sla de boeking op
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            // Sla het ww op en stuur 'm mee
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
