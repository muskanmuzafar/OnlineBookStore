using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Data;

namespace OnlineBookStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly BookStoreDbContext db;

        public HomeController(BookStoreDbContext context)
        {
            db = context;
        }

        public IActionResult Index()
        {
            var books = db.Books
                .AsNoTracking()
                .ToList();

            return View(books);
        }
    }
}