using Microsoft.EntityFrameworkCore;
using Paymnets.Api.Domain.Entities;

namespace Payments.Api.Infrastructure.Persistence
{
    public class PaymentsDbContext : DbContext
    {
        public PaymentsDbContext(DbContextOptions<PaymentsDbContext> options)
            : base(options)
        {
        }
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<AccountTransaction> AccountTransactions => Set<AccountTransaction>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Account>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Balance)
                    .HasPrecision(18, 2);
                entity.HasIndex(x => x.UserId)
                    .IsUnique();
            });

            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Amount)
                    .HasPrecision(18, 2);
                entity.HasIndex(x => x.OrderId)
                    .IsUnique();
            });

            modelBuilder.Entity<AccountTransaction>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Amount)
                    .HasPrecision(18, 2);
            });
        }
    }
}
