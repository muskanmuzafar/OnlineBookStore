using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Data;
using OnlineBookStore.Models;

namespace OnlineBookStore.Controllers
{
    public class AdminController : Controller
    {
        private readonly BookStoreDbContext db;

        public AdminController(BookStoreDbContext context)
        {
            db = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToAction("Login", "Auth");
            }

            ViewBag.TotalBooks = db.Books.Count();
            ViewBag.TotalOrders = db.Orders.Count();
            ViewBag.TotalCustomers = db.Users.Count();

            return View();
        }

        public IActionResult CreateBook()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToAction("Login", "Auth");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateBook(Book book)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToAction("Login", "Auth");
            }

            if (ModelState.IsValid)
            {
                db.Books.Add(book);
                db.SaveChanges();

                TempData["Success"] = "Book added successfully!";

                return RedirectToAction("Index");
            }

            return View(book);
        }

        public IActionResult Orders()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToAction("Login", "Auth");
            }

            var orders = db.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Book)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return View(orders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateOrderStatus(int id, string status)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToAction("Login", "Auth");
            }

            var allowedStatuses = new[]
            {
                "Pending",
                "Confirmed",
                "Shipped",
                "Delivered",
                "Cancelled"
            };

            if (!allowedStatuses.Contains(status))
            {
                TempData["Error"] = "Invalid order status.";
                return RedirectToAction("Orders");
            }

            var order = db.Orders.FirstOrDefault(o => o.OrderId == id);

            if (order != null)
            {
                order.Status = status;
                db.SaveChanges();

                TempData["Success"] =
                    "Order status updated successfully!";
            }
            else
            {
                TempData["Error"] = "Order not found.";
            }

            return RedirectToAction("Orders");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CancelOrder(int id)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToAction("Login", "Auth");
            }

            var order = db.Orders.FirstOrDefault(o => o.OrderId == id);

            if (order != null)
            {
                order.Status = "Cancelled";
                db.SaveChanges();

                TempData["Success"] = "Order cancelled successfully!";
            }

            return RedirectToAction("Orders");
        }
    }
}