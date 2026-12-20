using Orders.Api.Domain.Entities;
using Orders.Api.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;

namespace Orders.Api.Infrastructure.Persistence
{
    public class OrdersDbContext : DbContext
    {
        public OrdersDbContext(DbContextOptions<OrdersDbContext> options)
            : base(options)
        {
        }
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Amount).HasPrecision(18, 2);
            });
            modelBuilder.Entity<OutboxMessage>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.HasIndex(x => x.MessageId).IsUnique();
                entity.Property(x => x.MessageType).HasMaxLength(200).IsRequired();
                entity.Property(x => x.Payload).IsRequired();
            });
        }
    }
}
