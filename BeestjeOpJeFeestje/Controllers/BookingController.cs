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
            Console.WriteLine($"Name: {name}, Email: {email}, Phone: {phoneNumber}, Address: {address}");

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

            // Filter beschikbare beestjes
            var beschikbareBeestjes = alleBeestjes
                .Where(b => !geboekteBeestjeIds.Contains(b.Id))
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

            Console.WriteLine($"Name: {name}, Email: {email}, Phone: {phoneNumber}, Address: {address}");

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
                // Indien model niet geldig is, terug naar de vorige stap
                //return View(model);
            }

            // Haal de huidige klant op (gebruikers die ingelogd zijn)
            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                // Indien er geen gebruiker wordt gevonden, maak een nieuwe gebruiker aan
                user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    Address = model.Address,
                    Name = model.Name
                };

                // Maak de gebruiker aan in de database
                var result = await _userManager.CreateAsync(user);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                    //return View(model);
                }

                // Wijs de rol "Customer" toe aan de gebruiker
                await _userManager.AddToRoleAsync(user, "Customer");
            }

            // Maak een nieuwe boeking aan en vul deze met de gegevens uit het viewmodel
            var booking = new Booking
            {
                BookingDate = model.Date ?? DateTime.Now,
                TotalPrice = model.TotalPrice,
                CustomerId = user.Id  // Hier koppel je de klant aan de boeking
            };

            // Voeg de geselecteerde beestjes toe aan de boeking
            foreach (var beestjeId in model.SelectedBeestjes)
            {
                var bookingBeestje = new BookingBeestje
                {
                    BeestjeId = beestjeId,
                    Booking = booking
                };
                _context.BookingBeestjes.Add(bookingBeestje);
            }

            // Sla de boeking op in de database
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            // Maak een bevestiging voor de klant
            return RedirectToAction("Index", "Home");

        }


    }
}
