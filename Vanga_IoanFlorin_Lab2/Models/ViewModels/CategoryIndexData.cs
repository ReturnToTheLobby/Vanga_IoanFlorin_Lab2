using Vanga_IoanFlorin_Lab2.Models;

namespace Vanga_IoanFlorin_Lab2.ViewModels
{
    // Sarcina laborator 4: categoriile si cartile din categoria selectata
    public class CategoryIndexData
    {
        public IEnumerable<Category> Categories { get; set; } = default!;

        public IEnumerable<Book>? Books { get; set; }
    }
}
