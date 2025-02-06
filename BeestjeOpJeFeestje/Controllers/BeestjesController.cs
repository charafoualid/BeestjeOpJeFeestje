using Microsoft.AspNetCore.Mvc;

namespace BeestjeOpJeFeestje.Controllers
{
    public class BeestjesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
