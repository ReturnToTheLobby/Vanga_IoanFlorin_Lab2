using System.ComponentModel.DataAnnotations;

namespace Vanga_IoanFlorin_Lab2.Models
{
    public class Category
    {
        public int ID { get; set; }

        [Display(Name = "Category Name")]
        public string CategoryName { get; set; } = default!;

        [ScaffoldColumn(false)]
        public ICollection<BookCategory>? BookCategories { get; set; }
    }
}
