using BeestjeOpJeFeestje.Models;
using Database_Layer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.Net;

namespace BeestjeOpJeFeestje.Controllers
{
    public class BookingController : Controller
    {
        private readonly BeestjeOpJeFeestjeContext _context;

        public BookingController(BeestjeOpJeFeestjeContext context)
        {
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


    }
}
