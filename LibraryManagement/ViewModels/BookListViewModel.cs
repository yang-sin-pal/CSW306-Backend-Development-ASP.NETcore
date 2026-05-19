using LibraryManagement.Models;

namespace LibraryManagement.ViewModels
{
    public class BookListViewModel
    {
        public List<Book> Books { get; set; }
        public string Greeting { get; set; }
        public DateTime ServerTime { get; set; }
        public string LibraryName { get; set; }
        public int TotalBooks { get; set; }
    }
}
