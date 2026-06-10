using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Models.Context;
using LibraryManagement.Services;
using Microsoft.Extensions.Options;
using LibraryManagement.Settings;
using LibraryManagement.ViewModels;

namespace LibraryManagement.Controllers
{
    public class BooksRazorController : Controller
    {
        private readonly IDateTimeService _dateTimeService;
        private readonly LibraryManagementContext _context;
        private readonly IGreetingService _greetingService;
        private readonly LibrarySettings _librarySettings;

        public BooksRazorController(IDateTimeService dateTimeService,LibraryManagementContext context, IGreetingService greetingService, IOptions<LibrarySettings> libraryOptions)
        {
            _context = context;
            _dateTimeService = dateTimeService;
            _greetingService = greetingService;
            _librarySettings = libraryOptions.Value; 
        }

        public IActionResult Index()
        {
            var books = _context.Books.ToList();

            var viewModel = new BookListViewModel
            {
                Books = books,
                Greeting = _greetingService.GetGreeting(),
                ServerTime = _dateTimeService.Now,
                LibraryName = _librarySettings.LibraryName,
                TotalBooks = books.Count
            };

            //ViewData["ServerTime"] = _dateTimeService.Now;
            //ViewData["Greeting"] = _greetingService.GetGreeting();
            //ViewData["LibraryName"] = _librarySettings.LibraryName;
            //ViewData["MaxBooks"] = _librarySettings.MaxBooksPerUser;
            ViewData["OpenHour"] = _librarySettings.OpenHour;
            ViewData["Notifications"] = _librarySettings.EnableNotifications;

            return View("~/Views/Books/Index.cshtml",viewModel);
        }

        public IActionResult About([FromServices] IDateTimeService dateTimeService)
        {
            return Content($"Current server time: {dateTimeService.Now}");
        }
    }
}
 