using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using Payments.Api.Infrastructure.Persistence;
using System.Text;

namespace Payments.Api.Infrastructure.Messaging
{
    public class OutboxPublisher : BackgroundService
    {
        private readonly RabbitMqConnection _connection;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<OutboxPublisher> _logger;

        public OutboxPublisher(
            RabbitMqConnection connection,
            IServiceScopeFactory scopeFactory,
            ILogger<OutboxPublisher> logger)
        {
            _connection = connection;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            await using var channel = await _connection.CreateChannelAsync();
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await using var scope = _scopeFactory.CreateAsyncScope();

                    var db = scope.ServiceProvider
                        .GetRequiredService<PaymentsDbContext>();

                    var messages = await db.OutboxMessages
                        .Where(x => x.PublishedAt == null)
                        .OrderBy(x => x.OccurredAt)
                        .Take(20)
                        .ToListAsync(stoppingToken);

                    if (messages.Count == 0)
                    {
                        await Task.Delay(
                            TimeSpan.FromSeconds(2), stoppingToken);
                        continue;
                    }

                    foreach (var message in messages)
                    {
                        var properties = new BasicProperties
                        {
                            Persistent = true,
                            ContentType = "application/json",
                            MessageId = message.MessageId.ToString()
                        };
                        var body = Encoding.UTF8.GetBytes(message.Payload);
                        await channel.BasicPublishAsync(
                            exchange: "payments.exchange",
                            routingKey: "payment.completed",
                            mandatory: true,
                            basicProperties: properties,
                            body: body,
                            cancellationToken: stoppingToken);

                        message.PublishedAt = DateTime.UtcNow;
                        await db.SaveChangesAsync(stoppingToken);
                        _logger.LogInformation(
                            "Published outbox message {MessageId}",
                            message.MessageId);
                    }
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error publishing outbox messages.");
                    await Task.Delay(
                        TimeSpan.FromSeconds(5), stoppingToken);
                }
            }
        }
    }
}
