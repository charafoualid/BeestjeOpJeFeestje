using BeestjeOpJeFeestje.Models;
using Database_Layer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeestjeOpJeFeestje.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly BeestjeOpJeFeestjeContext _context;

        public AccountController(UserManager<IdentityUser> userManager, BeestjeOpJeFeestjeContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        //GET: Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        //POST: Register
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var generatedPassword = Guid.NewGuid().ToString().Substring(0, 8); // Simpel wachtwoord

                var user = new IdentityUser
                {
                    UserName = model.Name,  // Naam wordt de gebruikersnaam
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber
                };

                var result = await _userManager.CreateAsync(user, generatedPassword);

                if (result.Succeeded)
                {
                    // Address apart opslaan via SQL (Ik heb deze handmatig als column toegevoegd. Wist geen andere oplossing)
                    await _context.Database.ExecuteSqlRawAsync(
                        "UPDATE AspNetUsers SET Address = @p0 WHERE Id = @p1",
                        model.Address, user.Id
                    );

                    ViewBag.GeneratedPassword = generatedPassword;
                    return View("RegisterSuccess", model);
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return View(model);
        }

    }
}
