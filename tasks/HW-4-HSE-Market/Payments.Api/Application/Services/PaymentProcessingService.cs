using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Payments.Api.Domain.Entities;
using Payments.Api.Infrastructure.Persistence;
using Payments.Api.Infrastructure.Inbox;
using Payments.Api.Infrastructure.Outbox;
using Shared.Contracts.Events;

namespace Payments.Api.Application.Services
{
    public class PaymentProcessingService
    {
        private readonly PaymentsDbContext _db;
        public PaymentProcessingService(PaymentsDbContext db)
        {
            _db = db;
        }
        public async Task ProcessAsync(OrderCreatedEvent message)
        {
            await using var dbTransaction = await _db.Database.BeginTransactionAsync();
            var inboxInserted = await _db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO "InboxMessages"
                ("Id", "MessageId", "MessageType", "ProcessedAt")
            VALUES
                ({Guid.NewGuid()}, {message.MessageId},
                 {nameof(OrderCreatedEvent)}, {DateTime.UtcNow})
            ON CONFLICT ("MessageId") DO NOTHING
            """);

            if (inboxInserted == 0)
            {
                await dbTransaction.CommitAsync();
                return;
            }
            var account = await _db.Accounts
                .FromSqlInterpolated($"""
                SELECT * FROM "Accounts"
                WHERE "UserId" = {message.UserId}
                FOR UPDATE
                """)
                .FirstOrDefaultAsync();

            var succeeded = false;
            string? failureReason = null;
            if (message.Amount <= 0)
            {
                failureReason = "Invalid payment amount.";
            }
            else if (account == null)
            {
                failureReason = "Account not found.";
            }
            else if (account.Balance < message.Amount)
            {
                failureReason = "Insufficient funds.";
            }
            else
            {
                account.Balance -= message.Amount;
                succeeded = true;

                _db.AccountTransactions.Add(new AccountTransaction
                {
                    Id = Guid.NewGuid(),
                    AccountId = account.Id,
                    OrderId = message.OrderId,
                    Amount = message.Amount,
                    Type = TransactionType.Withdrawal
                });
            }
            _db.Payments.Add(new Payment
            {
                Id = Guid.NewGuid(),
                OrderId = message.OrderId,
                UserId = message.UserId,
                Amount = message.Amount,
                Status = succeeded
                    ? PaymentStatus.Success
                    : PaymentStatus.Failed
            });

            var completedEvent = new PaymentCompletedEvent
            {
                MessageId = Guid.NewGuid(),
                OrderId = message.OrderId,
                UserId = message.UserId,
                Succeeded = succeeded,
                FailureReason = failureReason
            };

            _db.OutboxMessages.Add(new OutboxMessage
            {
                Id = Guid.NewGuid(),
                MessageId = completedEvent.MessageId,
                MessageType = nameof(PaymentCompletedEvent),
                Payload = JsonSerializer.Serialize(completedEvent)
            });
            await _db.SaveChangesAsync();
            await dbTransaction.CommitAsync();
        }
    }
}
