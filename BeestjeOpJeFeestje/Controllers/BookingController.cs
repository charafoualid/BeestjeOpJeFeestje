using BeestjeOpJeFeestje.Models;
using Database_Layer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeestjeOpJeFeestje.Controllers
{
    public class BookingController : Controller
    {
        private readonly BeestjeOpJeFeestjeContext _context;

        public BookingController(BeestjeOpJeFeestjeContext context)
        {
            _context = context;
        }

        // GET: Read
        [HttpGet]
        public async Task<IActionResult> Booking(DateTime date, int step = 1, List<int>? selectedBeestjes = null)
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

            var model = new BookingViewModel
            {
                Step = step,
                Date = date,
                BeschikbareBeestjes = beschikbareBeestjes, // Fix: correcte filtering
                SelectedBeestjes = selectedBeestjes ?? new List<int>() // Fix: Zorgt dat dit nooit null is
            };

            return View(model);
        }

    }
}
