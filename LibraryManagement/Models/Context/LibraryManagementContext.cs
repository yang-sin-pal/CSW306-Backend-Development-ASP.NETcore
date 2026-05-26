using Microsoft.EntityFrameworkCore;
namespace LibraryManagement.Models.Context
{
    public class LibraryManagementContext : DbContext
    {
        public LibraryManagementContext(DbContextOptions<LibraryManagementContext> options) : base(options) { }
        public DbSet<Book> Books { get; set; }
        public DbSet<EBook> EBooks { get; set; }
        public DbSet<PrintBook> PrintBooks { get; set; }
        public DbSet<Author> Authors { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().Property(b => b.Price).HasPrecision(18, 2);

            modelBuilder.Entity<EBook>().HasBaseType<Book>();

            modelBuilder.Entity<PrintBook>().HasBaseType<Book>();
        }

    }
}
