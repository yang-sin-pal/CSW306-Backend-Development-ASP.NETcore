using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Author
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = "";

        //Navigation Property
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
