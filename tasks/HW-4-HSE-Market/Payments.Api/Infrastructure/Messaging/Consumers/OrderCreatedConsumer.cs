using Payments.Api.Application.Services;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared.Contracts.Events;
using System.Text;
using System.Text.Json;

namespace Payments.Api.Infrastructure.Messaging.Consumers
{
    public class OrderCreatedConsumer : BackgroundService
    {
        private readonly RabbitMqConnection _connection;
        private readonly ILogger<OrderCreatedConsumer> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        public OrderCreatedConsumer(
            RabbitMqConnection connection,
            ILogger<OrderCreatedConsumer> logger,
            IServiceScopeFactory scopeFactory)
        {
            _connection = connection;
            _logger = logger;
            _scopeFactory = scopeFactory;
        }
        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            await using var channel = await _connection.CreateChannelAsync();
            await channel.BasicQosAsync(
                prefetchSize: 0,
                prefetchCount: 1,
                global: false);
            var consumer = new AsyncEventingBasicConsumer(channel);
            consumer.ReceivedAsync += async (_, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var json = Encoding.UTF8.GetString(body);
                    var message = JsonSerializer.Deserialize<OrderCreatedEvent>(json);

                    if (message == null)
                    {
                        throw new InvalidOperationException(
                            "Invalid OrderCreatedEvent message.");
                    }
                    await using var scope = _scopeFactory.CreateAsyncScope();
                    var paymentService = scope.ServiceProvider.GetRequiredService<PaymentProcessingService>();
                    await paymentService.ProcessAsync(message);
                    _logger.LogInformation(
                        "Processed payment for order {OrderId}",
                        message.OrderId);
                    await channel.BasicAckAsync(
                        ea.DeliveryTag,
                        multiple: false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing order message.");

                    await channel.BasicNackAsync(
                        ea.DeliveryTag,
                        multiple: false,
                        requeue: true);
                }
            };
            await channel.BasicConsumeAsync(
                queue: "orders.created",
                autoAck: false,
                consumer: consumer);
            _logger.LogInformation(
                "OrderCreatedConsumer is listening to orders.created.");
            try
            {
                await Task.Delay(Timeout.Infinite, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("OrderCreatedConsumer is stopping.");
            }
        }
    }
}
