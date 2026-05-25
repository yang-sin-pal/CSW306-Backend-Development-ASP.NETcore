using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(100)]
        [Display(Name = "Book Title")]
        public string Title { get; set; } = "";

        public string? AuthorName { get; set; }

        public int? AuthorId { get; set; }

        //Navigation Property
        public Author? Author { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Range(1900, 2100)]
        public int PublishedYear { get; set; }

    }
}
