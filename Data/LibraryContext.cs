using Microsoft.EntityFrameworkCore;
using LibraryMS.Models;

namespace LibraryMS.Data
{
    // The DbContext manages database connections and coordinates data persistence operations
    public class LibraryContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Configures EF Core to target a local SQLite file named library.db
            optionsBuilder.UseSqlite("Data Source=library.db");
        }
    }
}