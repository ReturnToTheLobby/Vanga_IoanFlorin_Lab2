using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Vanga_IoanFlorin_Lab2.Data;
using Vanga_IoanFlorin_Lab2.Models;
using Vanga_IoanFlorin_Lab2.ViewModels;

namespace Vanga_IoanFlorin_Lab2.Pages.CategoryPages
{
    public class IndexModel : PageModel
    {
        private readonly Vanga_IoanFlorin_Lab2.Data.Vanga_IoanFlorin_Lab2Context _context;

        public IndexModel(Vanga_IoanFlorin_Lab2.Data.Vanga_IoanFlorin_Lab2Context context)
        {
            _context = context;
        }

        public IList<Category> Category { get;set; } = default!;

        public CategoryIndexData CategoryData { get; set; } = default!;
        public int CategoryID { get; set; }

        public async Task OnGetAsync(int? id)
        {
            CategoryData = new CategoryIndexData();

            // cartile unei categorii se obtin prin tabela de legatura BookCategory
            CategoryData.Categories = await _context.Category
                .Include(c => c.BookCategories!)
                    .ThenInclude(bc => bc.Book)
                        .ThenInclude(b => b.Author)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            if (id != null)
            {
                CategoryID = id.Value;
                Category category = CategoryData.Categories
                    .Where(c => c.ID == id.Value).Single();
                CategoryData.Books = category.BookCategories!
                    .Select(bc => bc.Book)
                    .OrderBy(b => b.Title);
            }
        }
    }
}
