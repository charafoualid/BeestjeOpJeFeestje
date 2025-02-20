using BeestjeOpJeFeestje.Models;
using Database_Layer;
using Database_Layer.Enums;
using Database_Layer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;


namespace BeestjeOpJeFeestje.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BeestjesController : Controller
    {
        private readonly BeestjeOpJeFeestjeContext _context;

        public BeestjesController(BeestjeOpJeFeestjeContext context)
        {
            _context = context;
        }

        //GET: Read
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var beestjes = await _context.Beestjes
                .Select(b => new BeestjesViewModel
                {
                    Id = b.Id,
                    Naam = b.Naam,
                    Type = b.Type,
                    Prijs = b.Prijs,
                    Afbeelding = b.Afbeelding
            }).ToListAsync();

            return View(beestjes);
        }

        //GET: Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var beestje = await _context.Beestjes
                .Select(b => new BeestjesViewModel
                {
                    Id = b.Id,
                    Naam = b.Naam,
                    Type = b.Type,
                    Prijs = b.Prijs,
                    Afbeelding = b.Afbeelding
                }).FirstOrDefaultAsync(b => b.Id == id);

            if (beestje == null)
            {
                return NotFound();
            }

            return View(beestje);
        }

        //POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var beestje = await _context.Beestjes
                 .FirstOrDefaultAsync(b => b.Id == id);

            if (beestje != null)
            {
                _context.Beestjes.Remove(beestje);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        //GET: Create
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.BeestjesTypes = Enum.GetValues(typeof(BeestjeType))
                .Cast<BeestjeType>()
                .Select(e => new SelectListItem
                {
                    Value = e.ToString(),
                    Text = e.ToString()
                }).ToList();

            return View();
        }

        //POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BeestjesViewModel model)
        {
            if (ModelState.IsValid)
            {
                var beestje = new Beestje
                {
                    Naam = model.Naam,
                    Type = model.Type,
                    Prijs = model.Prijs,
                    Afbeelding = "img/default.jpg" 
                };

                _context.Beestjes.Add(beestje);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            // Als er een fout is, moet de dropdown opnieuw worden gevuld
            ViewBag.BeestjesTypes = new SelectList(Enum.GetValues(typeof(BeestjeType)));

            return View(model);
        }

        // GET: Update
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var beestje = await _context.Beestjes.FindAsync(id);
            if (beestje == null)
            {
                return NotFound();
            }

            var model = new BeestjesViewModel
            {
                Id = beestje.Id,
                Naam = beestje.Naam,
                Type = beestje.Type,
                Prijs = beestje.Prijs,
                Afbeelding = beestje.Afbeelding
            };

            ViewBag.BeestjesTypes = Enum.GetValues(typeof(BeestjeType))
                .Cast<BeestjeType>()
                .Select(e => new SelectListItem
                {
                    Value = e.ToString(),
                    Text = e.ToString()
                }).ToList();

            return View(model);
        }

        //POST: Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BeestjesViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.BeestjesTypes = Enum.GetValues(typeof(BeestjeType))
                    .Cast<BeestjeType>()
                    .Select(e => new SelectListItem
                    {
                        Value = e.ToString(),
                        Text = e.ToString()
                    }).ToList();

                return View(model);
            }

            var beestje = await _context.Beestjes.FindAsync(id);
            if (beestje == null)
            {
                return NotFound();
            }

            beestje.Naam = model.Naam;
            beestje.Type = model.Type;
            beestje.Prijs = model.Prijs;
            //beestje.Afbeelding = model.Afbeelding; 

            _context.Update(beestje);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Details
        public async Task<IActionResult> Details(int id)
        {
            //var beestje = await _context.Beestjes
            //    .Include(b => b.BookingBeestjes)    // Laad de tussenliggende entiteit
            //    .ThenInclude(bb => bb.Booking)      // Laad de bijbehorende boeking
            //    .FirstOrDefaultAsync(b => b.Id == id);

            //if (beestje == null) return NotFound();

            //var viewModel = new BeestjeDetailsViewModel
            //{
            //    Beestje = beestje,
            //    Boekingen = beestje.BookingBeestjes.Select(bb => bb.Booking).ToList()
            //};

            return View();
        }

    }
}
