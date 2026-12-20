using Orders.Api.Domain.Entities;

namespace Orders.Api.DTO
{
    public class OrderResponse
    {
        public Guid Id { get; set; }
        public long UserId { get; set; }
        public decimal Amount { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
