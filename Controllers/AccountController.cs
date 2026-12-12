using FoodOrderingSystem.Models;
using FoodOrderingSystem.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrderingSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext context;

        public AccountController(ApplicationDbContext _context)
        {
            this.context = _context;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new User
                {
                    Username = model.Username,
                    Email = model.Email,
                    Password = model.Password, // In a real application, ensure to hash the password
                    FullName = model.FullName,
                    Address = model.Address,
                    Phone = model.Phone
                };
                context.Users.Add(user);
                context.SaveChanges();
                return RedirectToAction("#");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            var user = context.Users.FirstOrDefault(u => u.Username == model.Username && u.Password == model.Password);
            if (user != null)
            {
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("Username", user.Username);
                HttpContext.Session.SetString("IsAdmin", user.IsAdmin.ToString());

                return RedirectToAction("Index", "Home");
            }
            ModelState.AddModelError("", "Invalid username or password");
            return View(model);
        }

        [HttpGet]
        public IActionResult Profile()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login");
            }
            var user = context.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                return RedirectToAction("Login");
            }
            var model = new ProfileViewModel
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                Address = user.Address,
                Phone = user.Phone
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult Profile(ProfileViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userId = HttpContext.Session.GetInt32("UserId");
                var user = context.Users.FirstOrDefault(u => u.Id == userId);
                if (user != null)
                {
                    if (context.Users.Any(u => u.Email == model.Email && u.Id != userId))
                    {
                        ModelState.AddModelError("Email", "Email is already in use.");
                        return View(model);
                    }

                    user.Email = model.Email;
                    user.FullName = model.FullName;
                    user.Address = model.Address;
                    user.Phone = model.Phone;
                    context.SaveChanges();
                    TempData["Success"] = "Profile updated successfully.";
                    return RedirectToAction("Profile");
                }
            }
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteAccount()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var user = context.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Account");
            }

            var hasPendingOrders = context.Orders
                .Any(o => o.UserId == userId && o.Status == "Pending");

            if (hasPendingOrders)
            {
                TempData["Error"] = "You cannot delete your account while you have pending orders.";
                return RedirectToAction("Profile");
            }

            var userOrders = context.Orders
                .Where(o => o.UserId == userId)
                .ToList();

            context.Orders.RemoveRange(userOrders);
            context.Users.Remove(user);
            context.SaveChanges();

            HttpContext.Session.Clear();
            TempData["Success"] = "Your account has been deleted successfully.";
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            if (ModelState.IsValid)
            {
                var user = context.Users.Find(userId);
                if(user == null)
                {
                    return RedirectToAction("Login");
                }
                if (user.Password != model.CurrentPassword)
                {
                    ModelState.AddModelError("CurrentPassword", "Current password is incorrect.");
                    return View(model);
                }

                user.Password = model.NewPassword;
                context.SaveChanges();
                
                TempData["Success"] = "Password changed successfully.";
                return RedirectToAction("Profile");
            }
            return View(model);
        }
    }
}