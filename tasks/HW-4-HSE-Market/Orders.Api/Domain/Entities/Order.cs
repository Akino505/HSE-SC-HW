namespace Orders.Api.Domain.Entities
{
    public class Order
    {
        public Guid Id { get; set; }
        public long UserId { get; set; }
        public decimal Amount { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public enum OrderStatus
    {
        Pending,
        Paid,
        Failed
    }
}
