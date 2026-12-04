using System.ComponentModel.DataAnnotations;

namespace Vanga_IoanFlorin_Lab2.Models
{
    public class Publisher
    {
        public int ID { get; set; }

        [Display(Name = "Publisher Name")]
        public string PublisherName { get; set; } = default!;

        [ScaffoldColumn(false)]
        public ICollection<Book>? Books { get; set; } //navigation property
    }
}
