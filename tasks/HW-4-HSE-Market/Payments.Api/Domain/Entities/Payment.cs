namespace Payments.Api.Domain.Entities
{
    public class Payment
    {
        public Guid Id  { get; set; }
        public Guid OrderId { get; set; }
        public long UserId { get; set; }
        public decimal Amount { get; set; }
        public PaymentStatus Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
    public enum PaymentStatus
    {
        Pending,
        Success,
        Failed
    }
}
