using FoodOrderingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodOrderingSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("IsAdmin") == "True";
        }
        public IActionResult Dashboard()
        {
            if(!IsAdmin())
            {
                return RedirectToAction("Index", "Home");
            }
            ViewBag.TotalOrders = _context.Orders.Count();
            ViewBag.TotalUsers = _context.Users.Count();
            ViewBag.TotalItems = _context.FoodItems.Count();
            return View();

        }
        
        public IActionResult ManageMenu(int? categoryId, string searchString, bool? isAvailable, decimal? minPrice, decimal? maxaPrice, string sortOrder)
        {
            if(!IsAdmin())
            {
                return RedirectToAction("Index", "Home");
            }
            ViewBag.CurrentSort = sortOrder;
            ViewBag.NameSortParam = sortOrder == "name_desc" ? "name" : "name_desc";
            ViewBag.PriceSortParam = sortOrder == "price_asc" ? "price_desc" : "price_asc";
            ViewBag.CategorySortParam = sortOrder == "category" ? "category_desc" : "category_asc";

            var items = _context.FoodItems
                        .Include(f => f.Category)
                        .AsQueryable();
            if(categoryId.HasValue && categoryId > 0)
            {
                items = items.Where(f => f.CategoryId == categoryId);
                ViewBag.CurrentCategory = categoryId;
            }

            if(!string.IsNullOrEmpty(searchString))
            {
                items = items.Where(f => f.Name.Contains(searchString) ||
                                         f.Description.Contains(searchString));

                ViewBag.CurremtSearch = searchString;
            }

            if(isAvailable.HasValue)
            {
                items = items.Where(f => f.IsAvailable == isAvailable.Value);
                ViewBag.CurrentAvailability = isAvailable.Value;
            }

            if(minPrice.HasValue)
            {
                items = items.Where(f => f.Price >= minPrice.Value);
                ViewBag.MinPrice = minPrice.Value;
            }

            if(maxaPrice.HasValue)
            {
                items = items.Where(f => f.Price <= maxaPrice.Value);
                ViewBag.MaxPrice = maxaPrice.Value;
            }

            items = sortOrder switch
            {
                "name_asc" => items.OrderBy(f => f.Name),
                "name_desc" => items.OrderByDescending(f => f.Name),
                "price_asc" => items.OrderBy(f => f.Price),
                "price_desc" => items.OrderByDescending(f => f.Price),
                "category" => items.OrderBy(f => f.Category.Name),
                "category_desc" => items.OrderByDescending(f => f.Category.Name),
                _ => items.OrderBy(f => f.CategoryId).ThenBy(f => f.Name)
            };

            ViewBag.TotalItems = _context.FoodItems.Count();
            ViewBag.AvailableItems = _context.FoodItems.Count();
            ViewBag.UnavailableItems = _context.FoodItems.Count(f => !f.IsAvailable);
            ViewBag.CategoryCount = _context.Categories.Count();

            ViewBag.Categories = _context.Categories.ToList();

            return View(items.ToList());
        }
    }
}
