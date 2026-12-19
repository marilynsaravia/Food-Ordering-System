using FoodOrderingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace FoodOrderingSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext context;

        public HomeController(ApplicationDbContext _context)
        {
            this.context = _context;
        }
        public IActionResult Index()
        {
            var footiems = context.FoodItems.Where(f => f.IsAvailable).Take(6).ToList();
            ViewBag.Categories = context.Categories.ToList();
            return View(footiems);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
