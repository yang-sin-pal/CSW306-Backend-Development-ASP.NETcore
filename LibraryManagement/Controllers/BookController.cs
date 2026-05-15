using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        public class BookDto
        {
            public string Title { get; set; }
            public string Author { get; set; }
        }

        [HttpGet]
        public ActionResult<IEnumerable<BookDto>> GetBooks()
        {
            var books = new List<BookDto>
            {
                new BookDto { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald"},
                new BookDto { Title = "To kill a Mockingbird", Author = "Harper Lee"},
                new BookDto { Title = "1984", Author = "Geogre Orwell"}
            };
            return Ok(books);
        }
    }
}
