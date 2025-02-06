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
    }
}
