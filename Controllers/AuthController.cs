using System.Linq;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineBookStore.Data;
using OnlineBookStore.Models;

namespace OnlineBookStore.Controllers
{
    public class AuthController : Controller
    {
        private readonly BookStoreDbContext db;

        public AuthController(BookStoreDbContext context)
        {
            db = context;
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                var existingUser = db.Users.FirstOrDefault(
                    u => u.Email == user.Email
                );

                if (existingUser != null)
                {
                    ModelState.AddModelError(
                        "Email",
                        "Email already registered."
                    );
                    return View(user);
                }

                // Public registration always creates a Customer
                user.Role = "Customer";

                var passwordHasher = new PasswordHasher<User>();

                user.Password = passwordHasher.HashPassword(
                    user,
                    user.Password
                );

                db.Users.Add(user);
                db.SaveChanges();

                return RedirectToAction("Login");
            }

            return View(user);
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(User user)
        {
            var existingUser = db.Users.FirstOrDefault(
                u => u.Email == user.Email
            );

            if (existingUser == null)
            {
                ModelState.AddModelError(
                    "",
                    "Invalid Email or Password"
                );
                return View(user);
            }

            var passwordHasher = new PasswordHasher<User>();

            var result = passwordHasher.VerifyHashedPassword(
                existingUser,
                existingUser.Password,
                user.Password
            );

            if (result == PasswordVerificationResult.Success)
            {
                HttpContext.Session.SetInt32(
                    "UserId",
                    existingUser.Id
                );

                HttpContext.Session.SetString(
                    "UserName",
                    existingUser.FullName
                );

                HttpContext.Session.SetString(
                    "UserRole",
                    existingUser.Role
                );

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(
                "",
                "Invalid Email or Password"
            );

            return View(user);
        }

        // Admin Login Page
        public IActionResult AdminLogin()
        {
            return View();
        }

        // Admin Login
        [HttpPost]
        public IActionResult AdminLogin(User user)
        {
            var existingUser = db.Users.FirstOrDefault(
                u => u.Email == user.Email
            );

            if (existingUser == null ||
                existingUser.Role != "Admin")
            {
                ModelState.AddModelError(
                    "",
                    "Invalid Admin Email or Password"
                );
                return View(user);
            }

            var passwordHasher = new PasswordHasher<User>();

            var result = passwordHasher.VerifyHashedPassword(
                existingUser,
                existingUser.Password,
                user.Password
            );

            if (result == PasswordVerificationResult.Success)
            {
                HttpContext.Session.SetInt32(
                    "UserId",
                    existingUser.Id
                );

                HttpContext.Session.SetString(
                    "UserName",
                    existingUser.FullName
                );

                HttpContext.Session.SetString(
                    "UserRole",
                    existingUser.Role
                );

                return RedirectToAction("Index", "Admin");
            }

            ModelState.AddModelError(
                "",
                "Invalid Admin Email or Password"
            );

            return View(user);
        }

        // Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Home");
        }
    }
}