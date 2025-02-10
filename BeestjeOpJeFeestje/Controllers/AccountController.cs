using BeestjeOpJeFeestje.Models;
using Database_Layer;
using Database_Layer.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeestjeOpJeFeestje.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly BeestjeOpJeFeestjeContext _context;

        public AccountController(UserManager<ApplicationUser> userManager, BeestjeOpJeFeestjeContext context)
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

                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    Address = model.Address,
                    Name = model.Name,
                };

                var result = await _userManager.CreateAsync(user, generatedPassword);

                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                        Console.WriteLine("Error: " + error.Description); // Log fouten in de console
                    }
                    return View(model);
                }

                ViewBag.GeneratedPassword = generatedPassword;
                return View("RegisterSuccess", model);

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return View(model);
        }

    }
}
