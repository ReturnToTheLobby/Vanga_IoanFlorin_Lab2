using Microsoft.EntityFrameworkCore;
using Vanga_IoanFlorin_Lab2.Models;

namespace Vanga_IoanFlorin_Lab2.Data
{
    public class Vanga_IoanFlorin_Lab2Context : DbContext
    {
        public Vanga_IoanFlorin_Lab2Context (DbContextOptions<Vanga_IoanFlorin_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Vanga_IoanFlorin_Lab2.Models.Book> Book { get; set; } = default!;

        public DbSet<Vanga_IoanFlorin_Lab2.Models.Publisher> Publisher { get; set; } = default!;

        public DbSet<Vanga_IoanFlorin_Lab2.Models.Author> Author { get; set; } = default!;

        public DbSet<Vanga_IoanFlorin_Lab2.Models.Category> Category { get; set; } = default!;

        public DbSet<Vanga_IoanFlorin_Lab2.Models.BookCategory> BookCategory { get; set; } = default!;

        public DbSet<Vanga_IoanFlorin_Lab2.Models.Member> Member { get; set; } = default!;

        public DbSet<Vanga_IoanFlorin_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;
    }
}
