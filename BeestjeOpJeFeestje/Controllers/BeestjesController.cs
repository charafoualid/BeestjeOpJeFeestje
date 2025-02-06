using BeestjeOpJeFeestje.Models;
using Database_Layer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeestjeOpJeFeestje.Controllers
{
    public class BeestjesController : Controller
    {
        private readonly BeestjeOpJeFeestjeContext _context;

        public BeestjesController(BeestjeOpJeFeestjeContext context)
        {
            _context = context;
        }

        //GET: Read
        public async Task<IActionResult> Index()
        {
            var beestjes = await _context.Beestjes
                .Select(b => new BeestjesViewModel
                {
                    Id = b.Id,
                    Naam = b.Naam,
                    Type = b.Type.ToString(),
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
                    Type = b.Type.ToString(),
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

    }
}
