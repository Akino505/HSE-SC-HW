namespace Payments.Api.Domain.Entities
{
    public class AccountTransaction
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
        public Guid? OrderId { get; set; }
        public decimal Amount { get; set; }
        public TransactionType Type { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
    public enum TransactionType
    {
        Deposit,
        Withdrawal
    }
}
