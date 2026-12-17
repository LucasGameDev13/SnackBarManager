using Microsoft.EntityFrameworkCore;
using SnackBarManager.Models;

namespace SnackBarManager.Data
{
    public class AppDataBase : DbContext
    {
        public AppDataBase(DbContextOptions<AppDataBase> options) : base(options)
        {

        }

        public DbSet<Category> Category { get; set; }
        public DbSet<Transaction> Transaction { get; set; }
        public DbSet<Finance> Finance { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                    new Category { CategoryId = "savorySnacks", Name = "Savory Snacks" },
                    new Category { CategoryId = "sandwiches", Name = "Sandwiches" },
                    new Category { CategoryId = "sweets", Name = "Sweets" },
                    new Category { CategoryId = "drinks", Name = "Drinks" }
                );

            modelBuilder.Entity<Transaction>().HasData(
                    new Transaction { TransactionId = "incomes", TransactionType = "Income" },
                    new Transaction { TransactionId = "expenses", TransactionType = "Expense" }
                );

            base.OnModelCreating(modelBuilder);
        }


    }
}
