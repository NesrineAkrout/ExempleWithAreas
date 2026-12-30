using ExempleWithAreas.Models;
using Microsoft.AspNetCore.Mvc;

namespace ExempleWithAreas.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Price = 2500 },
                new Product { Id = 2, Name = "Smartphone", Price = 1200 },
            };

            return View(products);
        }
    }
}
