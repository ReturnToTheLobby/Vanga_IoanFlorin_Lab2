using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vanga_IoanFlorin_Lab2.Models
{
    public class Book
    {
        public int ID { get; set; }

        [Display(Name = "Book Title")]
        public string Title { get; set; } = default!;

        [Column(TypeName = "decimal(6, 2)")]
        public decimal Price { get; set; }

        [Display(Name = "Publishing Date")]
        [DataType(DataType.Date)]
        public DateTime PublishingDate { get; set; }

        [Display(Name = "Author")]
        public int? AuthorID { get; set; }

        public Author? Author { get; set; } //navigation property

        [Display(Name = "Publisher")]
        public int? PublisherID { get; set; }

        public Publisher? Publisher { get; set; } //navigation property

        public ICollection<Borrowing>? Borrowings { get; set; }

        [Display(Name = "Categories")]
        public ICollection<BookCategory>? BookCategories { get; set; }
    }
}
