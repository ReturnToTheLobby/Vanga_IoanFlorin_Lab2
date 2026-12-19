using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vanga_IoanFlorin_Lab2.Models
{
    public class Book
    {
        public int ID { get; set; }

        // Sarcina laborator 2: titlul este obligatoriu, intre 3 si 150 de caractere
        [Display(Name = "Book Title")]
        [Required(ErrorMessage = "Titlul cartii este obligatoriu")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "Titlul trebuie sa aiba intre 3 si 150 de caractere")]
        public string Title { get; set; } = default!;

        [Column(TypeName = "decimal(6, 2)")]
        [Range(0.01, 500)]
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
