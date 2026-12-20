namespace Payments.Api.Domain.Entities
{
    public class Account
    {
        public Guid Id { get; set; }
        public long UserId { get; set; }
        public decimal Balance { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
