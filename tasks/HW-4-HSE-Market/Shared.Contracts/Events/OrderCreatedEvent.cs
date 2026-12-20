using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Contracts.Events
{
    public class OrderCreatedEvent
    {
        public Guid MessageId { get; set; }
        public Guid OrderId { get; set; }
        public long UserId { get; set; }
        public decimal Amount { get; set; }
        public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
    }
}
