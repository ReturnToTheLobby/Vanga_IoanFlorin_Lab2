using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Vanga_IoanFlorin_Lab2.Data;
using Vanga_IoanFlorin_Lab2.Models;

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

        public async Task OnGetAsync()
        {
            Category = await _context.Category.ToListAsync();
        }
    }
}
