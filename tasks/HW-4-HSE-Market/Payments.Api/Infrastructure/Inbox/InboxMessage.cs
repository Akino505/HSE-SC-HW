namespace Payments.Api.Infrastructure.Inbox
{
    public class InboxMessage
    {
        public Guid Id { get; set; }
        public Guid MessageId { get; set; }
        public string MessageType { get; set; } = string.Empty;
        public DateTime ProccessedAt { get; set; } = DateTime.UtcNow;
    }
}
