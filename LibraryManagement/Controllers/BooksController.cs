using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Models.Context;
using LibraryManagement.Services;

namespace LibraryManagement.Controllers
{
    public class BooksController : Controller
    {
        private readonly IDateTimeService _dateTimeService;
        private readonly LibraryManagementContext _context;

        public BooksController(IDateTimeService dateTimeService,LibraryManagementContext context)
        {
            _context = context;
            _dateTimeService = dateTimeService;
        }

        public IActionResult Index()
        {
            var books = _context.Book.ToList();

            ViewData["ServerTime"] = _dateTimeService.Now;

            return View(books);
        }

        public IActionResult About([FromServices] IDateTimeService dateTimeService)
        {
            return Content($"Current server time: {dateTimeService.Now}");
        }
    }
}
