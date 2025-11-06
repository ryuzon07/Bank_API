using Microsoft.EntityFrameworkCore;
using BankApi.Entities;

namespace BankApi.Data
{
    public class BankDbContext(DbContextOptions<BankDbContext> options) : DbContext(options)
    {
        public DbSet<Bank> Banks => Set<Bank>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Bank>().HasData(
                new Bank
                {
                    Id = 1,
                    AccountHolderName = "John Doe",
                    AccountNumber = "1234567890",
                    AccountType = "Savings",
                    BankName = "Bank of Examples"
                },
                new Bank
                {
                    Id = 2,
                    AccountHolderName = "Jane Smith",
                    AccountNumber = "0987654321",
                    AccountType = "Checking",
                    BankName = "Sample Bank"
                }
            );
        }
    }
}
