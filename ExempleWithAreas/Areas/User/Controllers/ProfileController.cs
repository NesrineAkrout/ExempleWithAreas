using Microsoft.AspNetCore.Mvc;

namespace ExempleWithAreas.Areas.User.Controllers
{
    [Area("User")]
    public class ProfileController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Username = "Utilisateur123";
            ViewBag.Email = "user@example.com";

            return View();
        }
    }
}
