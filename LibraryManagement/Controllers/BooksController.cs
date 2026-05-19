using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Models.Context;
using LibraryManagement.Services;

namespace LibraryManagement.Controllers
{
    public class BooksController : Controller
    {
        private readonly IDateTimeService _dateTimeService;
        private readonly LibraryManagementContext _context;
        private readonly IGreetingService _greetingService;

        public BooksController(IDateTimeService dateTimeService,LibraryManagementContext context, IGreetingService greetingService)
        {
            _context = context;
            _dateTimeService = dateTimeService;
            _greetingService = greetingService;
        }

        public IActionResult Index()
        {
            var books = _context.Book.ToList();

            ViewData["ServerTime"] = _dateTimeService.Now;
            ViewData["Greeting"] = _greetingService.GetGreeting();

            return View(books);
        }

        public IActionResult About([FromServices] IDateTimeService dateTimeService)
        {
            return Content($"Current server time: {dateTimeService.Now}");
        }
    }
}
