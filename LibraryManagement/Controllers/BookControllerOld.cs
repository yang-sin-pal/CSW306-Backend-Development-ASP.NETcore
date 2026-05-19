using LibraryManagement.Models.Context;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookControllerOld : ControllerBase
    {
        private readonly LibraryManagementContext _context;
        public BookControllerOld(LibraryManagementContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Book>> GetBooks()
        {
            var books = _context.Book.ToList();
            return Ok(books);
        }
        //public class BookDto
        //{
        //    public string Title { get; set; }
        //    public string Author { get; set; }
        //}

        //[HttpGet]
        //public ActionResult<IEnumerable<BookDto>> GetBooks()
        //{
        //    var books = new List<BookDto>
        //    {
        //        new BookDto { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald"},
        //        new BookDto { Title = "To kill a Mockingbird", Author = "Harper Lee"},
        //        new BookDto { Title = "1984", Author = "Geogre Orwell"}
        //    };
        //    return Ok(books);
        //}
    }
}
