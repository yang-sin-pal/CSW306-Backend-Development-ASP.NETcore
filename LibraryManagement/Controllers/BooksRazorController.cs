using LibraryManagement.Hubs;
using LibraryManagement.Models;
using LibraryManagement.Models.Context;
using LibraryManagement.Services;
using LibraryManagement.Settings;
using LibraryManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace LibraryManagement.Controllers
{
    public class BooksRazorController : Controller
    {
        private readonly IDateTimeService _dateTimeService;
        private readonly LibraryManagementContext _context;
        private readonly IGreetingService _greetingService;
        private readonly LibrarySettings _librarySettings;
        private readonly IHubContext<NotificationHub> _hubContext;

        public BooksRazorController(
            IDateTimeService dateTimeService,
            LibraryManagementContext context, 
            IGreetingService greetingService, 
            IOptions<LibrarySettings> libraryOptions, 
            IHubContext<NotificationHub> hubContext)
        {
            _context = context;
            _dateTimeService = dateTimeService;
            _greetingService = greetingService;
            _librarySettings = libraryOptions.Value;
            _hubContext = hubContext;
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

        public async Task<IActionResult> AddDemoBook()
        {
            var robert = await _context.Authors.FirstOrDefaultAsync(a => a.Name == "Robert Martin");
                
            //    new Author
            //{
            //    Name = "Robert Martin"
            //};

            var book = new EBook
            {
                Title = "SignalR Fundamentals",
                Price = 19.99m,
                PublishedYear = 2024,
                FileSizeMB = 5.5,
                Author = robert
            };

            _context.Books.Add(book);

            await _context.SaveChangesAsync();

            await _hubContext.Clients.All.SendAsync(
                "ReceiveNotification", 
                $"New book added: {book.Title} at {DateTime.Now}");

            return RedirectToAction("Index");
        }
    }
}
 