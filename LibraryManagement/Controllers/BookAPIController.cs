using LibraryManagement.Models.Context;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookAPIController : ControllerBase
    {
        private readonly LibraryManagementContext _context;
        public BookAPIController(LibraryManagementContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetAll()
        {
            return await _context.Books.AsNoTracking().ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> Get(int id)
        {
            var book = await _context.Books.FindAsync(id);

            Console.WriteLine(_context.Entry(book).State);

            return book == null ? NotFound() : Ok(book);
        }

        [HttpGet("test-cache/{id}")]
        public async Task<IActionResult> TestCache(int id)
        {
            Console.WriteLine("FIRST QUERY");

            var book1 = await _context.Books.FindAsync(id);

            Console.WriteLine("SECOND QUERY");

            var book2 = await _context.Books.FindAsync(id);

            return Ok(new
            {
                First = book1,
                Second = book2
            });
        }

        [HttpPost]
        public async Task<ActionResult<Book>> Create(Book book)
        {
            if (!ModelState.IsValid)
            { 
                return BadRequest(ModelState);
            }
            _context.Books.Add(book);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                    nameof(Get),
                    new { id = book.Id},
                    book
                );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Book book)
        {
            if (id != book.Id)
            {
                return BadRequest();
            }

            _context.Entry(book).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}/saferupdate")]
        public async Task<IActionResult> SaferUpdate(int id, Book book)
        {
            if (id != book.Id)
            {
                return BadRequest();
            }
            var existingBook = await _context.Books.FindAsync(book.Id);

            if (existingBook == null)
            {
                return NotFound();
            }

            existingBook.Title = book.Title;
            existingBook.Author = book.Author;
            existingBook.Price = book.Price;
            existingBook.PublishedYear = book.PublishedYear;

            await _context.SaveChangesAsync();

            return NoContent();

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            _context.Books.Remove(book);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        //[HttpGet]
        //public ActionResult<IEnumerable<Book>> GetBooks()
        //{
        //    var books = _context.Book.ToList();
        //    return Ok(books);
        //}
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
