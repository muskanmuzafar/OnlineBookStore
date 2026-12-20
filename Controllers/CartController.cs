using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Data;
using OnlineBookStore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace OnlineBookStore.Controllers
{
    public class CartController : Controller
    {
        private readonly BookStoreDbContext db;
        private const string CartSessionKey = "ShoppingCart";

        public CartController(BookStoreDbContext context)
        {
            db = context;
        }

        public IActionResult Index()
        {
            return View(GetCart());
        }

        public IActionResult Add(int id)
        {
            var defaultBook = GetDefaultBook(id);
            Book? book = null;

            if (defaultBook != null)
            {
                book = db.Books.FirstOrDefault(
                    b => b.Title == defaultBook.Title);
            }
            else
            {
                book = db.Books.FirstOrDefault(b => b.Id == id);
            }

            if (book == null && defaultBook != null)
            {
                book = new Book
                {
                    Title = defaultBook.Title,
                    Author = defaultBook.Author,
                    Price = defaultBook.Price,
                    Category = defaultBook.Category,
                    Stock = defaultBook.Stock,
                    Image = defaultBook.Image
                };

                db.Books.Add(book);
                db.SaveChanges();
            }

            if (book == null)
                return RedirectToAction("Index", "Home");

            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.BookId == book.Id);

            if (item == null)
            {
                cart.Add(new CartItem
                {
                    BookId = book.Id,
                    Title = book.Title,
                    Price = book.Price,
                    Quantity = 1,
                    Image = book.Image
                });
            }
            else
            {
                item.Quantity++;
            }

            SaveCart(cart);
            return RedirectToAction("Index");
        }

        private Book? GetDefaultBook(int id)
        {
            var books = new List<Book>
            {
                new Book
                {
                    Id = 1,
                    Title = "C# Programming",
                    Author = "John Smith",
                    Price = 1500,
                    Category = "Programming",
                    Stock = 10,
                    Image = "/images/book1.jpg.jpg"
                },
                new Book
                {
                    Id = 2,
                    Title = "Web Development",
                    Author = "David Miller",
                    Price = 1200,
                    Category = "Web Design",
                    Stock = 15,
                    Image = "/images/book2.jpg.jpg"
                },
                new Book
                {
                    Id = 3,
                    Title = "Database Systems",
                    Author = "Thomas Connolly",
                    Price = 1800,
                    Category = "Database",
                    Stock = 8,
                    Image = "/images/book3.jpg.jpg"
                }
            };

            return books.FirstOrDefault(b => b.Id == id);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateQuantity(int id, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.BookId == id);

            if (item != null)
            {
                if (quantity <= 0)
                    cart.Remove(item);
                else
                    item.Quantity = quantity;
            }

            SaveCart(cart);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Auth");

            var cart = GetCart();

            if (!cart.Any())
                return RedirectToAction("Index");

            ViewBag.Cart = cart;
            ViewBag.Total = cart.Sum(c => c.Price * c.Quantity);

            var userId = HttpContext.Session.GetInt32("UserId");
            var user = db.Users.FirstOrDefault(u => u.Id == userId);

            var model = new Order
            {
                FullName = user?.FullName ?? "",
                Email = user?.Email ?? "",
                PaymentMethod = "Cash on Delivery"
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult PlaceOrder(Order details)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Auth");

            var cart = GetCart();

            if (!cart.Any())
                return RedirectToAction("Index");

            var user = db.Users.FirstOrDefault(u => u.Id == userId.Value);

            if (user == null)
                return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid)
            {
                ViewBag.Cart = cart;
                ViewBag.Total = cart.Sum(c => c.Price * c.Quantity);
                return View("Checkout", details);
            }

            // Pehle tamam books aur stock check karo.
            var orderBooks = new List<(CartItem Item, Book Book)>();

            foreach (var item in cart)
            {
                var book = db.Books.FirstOrDefault(
                    b => b.Title == item.Title);

                if (book == null)
                {
                    book = db.Books.FirstOrDefault(
                        b => b.Id == item.BookId);
                }

                if (book == null)
                {
                    var defaultBook = GetDefaultBookByTitle(item.Title);

                    if (defaultBook != null)
                    {
                        book = new Book
                        {
                            Title = defaultBook.Title,
                            Author = defaultBook.Author,
                            Price = defaultBook.Price,
                            Category = defaultBook.Category,
                            Stock = defaultBook.Stock,
                            Image = defaultBook.Image
                        };

                        db.Books.Add(book);
                        db.SaveChanges();
                    }
                }

                if (book == null || book.Stock < item.Quantity)
                {
                    TempData["Error"] =
                        "Book unavailable or insufficient stock.";
                    return RedirectToAction("Index");
                }

                orderBooks.Add((item, book));
            }

            var order = new Order
            {
                UserName = user.FullName,
                FullName = details.FullName,
                PhoneNumber = details.PhoneNumber,
                Email = details.Email,
                Address = details.Address,
                City = details.City,
                PostalCode = details.PostalCode,
                PaymentMethod = details.PaymentMethod,
                OrderNotes = details.OrderNotes,
                OrderDate = DateTime.Now,
                Status = "Pending",
                TotalAmount = 0
            };

            foreach (var entry in orderBooks)
            {
                var item = entry.Item;
                var book = entry.Book;

                order.TotalAmount += book.Price * item.Quantity;

                order.OrderItems.Add(new OrderItem
                {
                    BookId = book.Id,
                    Book = book,
                    Quantity = item.Quantity,
                    Price = book.Price
                });

                book.Stock -= item.Quantity;
            }

            db.Orders.Add(order);
            db.SaveChanges();

            SaveCart(new List<CartItem>());

            TempData["Success"] =
                "Your order has been placed successfully!";

            return RedirectToAction("MyOrders");
        }

        private Book? GetDefaultBookByTitle(string title)
        {
            var books = new List<Book>
            {
                new Book
                {
                    Title = "C# Programming",
                    Author = "John Smith",
                    Price = 1500,
                    Category = "Programming",
                    Stock = 10,
                    Image = "/images/book1.jpg.jpg"
                },
                new Book
                {
                    Title = "Web Development",
                    Author = "David Miller",
                    Price = 1200,
                    Category = "Web Design",
                    Stock = 15,
                    Image = "/images/book2.jpg.jpg"
                },
                new Book
                {
                    Title = "Database Systems",
                    Author = "Thomas Connolly",
                    Price = 1800,
                    Category = "Database",
                    Stock = 8,
                    Image = "/images/book3.jpg.jpg"
                }
            };

            return books.FirstOrDefault(b => b.Title == title);
        }

        public IActionResult MyOrders()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Auth");

            var user = db.Users.FirstOrDefault(u => u.Id == userId.Value);

            if (user == null)
                return RedirectToAction("Login", "Auth");

            var orders = db.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Book)
                .Where(o => o.UserName == user.FullName)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return View(orders);
        }

        private List<CartItem> GetCart()
        {
            var data = HttpContext.Session.GetString(CartSessionKey);

            if (string.IsNullOrEmpty(data))
                return new List<CartItem>();

            return JsonSerializer.Deserialize<List<CartItem>>(data)
                   ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            var data = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString(CartSessionKey, data);
        }
    }
}