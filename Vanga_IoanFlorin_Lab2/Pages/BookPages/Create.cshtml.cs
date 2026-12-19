using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Vanga_IoanFlorin_Lab2.Data;
using Vanga_IoanFlorin_Lab2.Models;

namespace Vanga_IoanFlorin_Lab2.Pages.BookPages
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : BookCategoriesPageModel
    {
        private readonly Vanga_IoanFlorin_Lab2.Data.Vanga_IoanFlorin_Lab2Context _context;

        public CreateModel(Vanga_IoanFlorin_Lab2.Data.Vanga_IoanFlorin_Lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            PopulateDropDownLists();

            var book = new Book();
            book.BookCategories = new List<BookCategory>();

            PopulateAssignedCategoryData(_context, book);

            return Page();
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync(string[] selectedCategories)
        {
            var newBook = new Book();
            newBook.BookCategories = new List<BookCategory>();
            if (selectedCategories != null)
            {
                foreach (var cat in selectedCategories)
                {
                    var catToAdd = new BookCategory
                    {
                        CategoryID = int.Parse(cat)
                    };
                    newBook.BookCategories.Add(catToAdd);
                }
            }

            Book.BookCategories = newBook.BookCategories;

            if (!ModelState.IsValid)
            {
                // reafisam formularul pastrand categoriile bifate
                PopulateDropDownLists();
                PopulateAssignedCategoryData(_context, Book);
                return Page();
            }

            _context.Book.Add(Book);
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }

        private void PopulateDropDownLists()
        {
            var authorList = _context.Author.Select(x => new
            {
                x.ID,
                FullName = x.LastName + " " + x.FirstName
            });
            ViewData["AuthorID"] = new SelectList(authorList, "ID", "FullName");
            ViewData["PublisherID"] = new SelectList(_context.Publisher, "ID", "PublisherName");
        }
    }
}
