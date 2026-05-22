using Microsoft.EntityFrameworkCore;
namespace LibraryManagement.Models.Context
{
    public class LibraryManagementContext : DbContext
    {
        public LibraryManagementContext(DbContextOptions<LibraryManagementContext> options) : base(options) { }
        public DbSet<Book> Books { get; set; }
    }
}
