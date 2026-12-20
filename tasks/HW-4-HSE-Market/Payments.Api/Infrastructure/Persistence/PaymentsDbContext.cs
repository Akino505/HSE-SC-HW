using Microsoft.EntityFrameworkCore;
using Payments.Api.Domain.Entities;
using Payments.Api.Infrastructure.Inbox;
using Payments.Api.Infrastructure.Outbox;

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
        public DbSet<InboxMessage> InboxMessages => Set<InboxMessage>();
        public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<InboxMessage>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasIndex(x => x.MessageId)
                    .IsUnique();

                entity.Property(x => x.MessageType)
                    .HasMaxLength(200)
                    .IsRequired();
            });

            modelBuilder.Entity<OutboxMessage>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasIndex(x => x.MessageId)
                    .IsUnique();

                entity.Property(x => x.MessageType)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(x => x.Payload)
                    .IsRequired();
            });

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
