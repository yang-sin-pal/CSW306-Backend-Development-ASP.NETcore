using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Models.Context;

namespace LibraryManagement.Controllers
{
    public class BooksController : Controller
    {
        private readonly LibraryManagementContext _context;

        public BooksController(LibraryManagementContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var books = _context.Book.ToList();
            return View(books);
        }
    }
}
