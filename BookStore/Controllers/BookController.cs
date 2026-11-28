using BookStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers
{
    public class BooksController : Controller
    {
        
        private static readonly List<Book> _books = new()
        {
            new Book { Id = 1, Title = "Clean Code",               Author = "Robert C. Martin", Price = 450 },
            new Book { Id = 2, Title = "The Pragmatic Programmer", Author = "Andrew Hunt",      Price = 500 },
            new Book { Id = 3, Title = "C# in Depth",              Author = "Jon Skeet",        Price = 600 },
            new Book { Id = 4, Title = "Design Patterns",          Author = "Erich Gamma",      Price = 550 },
        };

        
        public IActionResult Index()
        {
            return View(_books);
        }

        
        public IActionResult Details(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound();          

            return View(book);
        }
            
        public IActionResult GetBooks(int id)
        {
            if (id == 0)
                return Json(_books);

            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound();

            return Json(book);
        }

        
        public IActionResult RedirectDemo()
        {
            return RedirectToAction(nameof(GetBooks));
        }

        
        public IActionResult ContentDemo()
        {
            return Content("<h1>Hello from Content</h1>", "text/html");
        }
    }
}