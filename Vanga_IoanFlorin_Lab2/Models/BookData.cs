namespace Vanga_IoanFlorin_Lab2.Models
{
    public class BookData
    {
        public IEnumerable<Book> Books { get; set; } = default!;

        public IEnumerable<Category>? Categories { get; set; }

        public IEnumerable<BookCategory>? BookCategories { get; set; }
    }
}
