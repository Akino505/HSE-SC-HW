using Microsoft.EntityFrameworkCore;
using Orders.Api.Domain.Entities;
using Orders.Api.Infrastructure.Persistence;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared.Contracts.Events;
using System.Text;
using System.Text.Json;

namespace Orders.Api.Infrastructure.Messaging.Consumers
{
    public class PaymentCompletedConsumer : BackgroundService
    {
        private readonly RabbitMqConnection _connection;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<PaymentCompletedConsumer> _logger;
        public PaymentCompletedConsumer(
            RabbitMqConnection connection,
            IServiceScopeFactory scopeFactory,
            ILogger<PaymentCompletedConsumer> logger)
        {
            _connection = connection;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await using var channel = await _connection.CreateChannelAsync();
            await channel.BasicQosAsync(0, 1, false);
            var consumer = new AsyncEventingBasicConsumer(channel);
            consumer.ReceivedAsync += async (_, ea) =>
            {
                try
                {
                    var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                    var message = JsonSerializer.Deserialize<PaymentCompletedEvent>(json);
                    if (message == null)
                    {
                        throw new InvalidOperationException("Invalid PaymentCompletedEvent.");
                    }

                    await using var scope = _scopeFactory.CreateAsyncScope();
                    var db = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();
                    var order = await db.Orders.FirstOrDefaultAsync(x => x.Id == message.OrderId, stoppingToken);
                    if (order != null && order.Status == OrderStatus.Pending)
                    {
                        order.Status = message.Succeeded
                            ? OrderStatus.Paid
                            : OrderStatus.Failed;

                        await db.SaveChangesAsync(stoppingToken);
                    }
                    _logger.LogInformation("Payment result processed for order {OrderId}", message.OrderId);
                    await channel.BasicAckAsync(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing payment result.");
                    await channel.BasicNackAsync(ea.DeliveryTag, false, true);
                }
            };

            await channel.BasicConsumeAsync(
                queue: "payments.completed",
                autoAck: false,
                consumer: consumer);
            _logger.LogInformation("PaymentCompletedConsumer is listening.");
            try
            {
                await Task.Delay(Timeout.Infinite, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("PaymentCompletedConsumer is stopping.");
            }
        }
    }
}
