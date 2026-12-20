using RabbitMQ.Client;

namespace Payments.Api.Infrastructure.Messaging
{
    public class RabbitMqTopology
    {
        private readonly RabbitMqConnection _connection;
        public RabbitMqTopology(RabbitMqConnection connection)
        {
            _connection = connection;
        }
        public async Task InitializeAsync()
        {
            await using var channel = await _connection.CreateChannelAsync();
            await channel.ExchangeDeclareAsync(
                exchange: "orders.exchange",
                type: ExchangeType.Direct,
                durable: true);

            await channel.QueueDeclareAsync(
                queue: "orders.created",
                durable: true,
                exclusive: false,
                autoDelete: false);

            await channel.QueueBindAsync(
                queue: "orders.created",
                exchange: "orders.exchange",
                routingKey: "order.created");

            await channel.ExchangeDeclareAsync(
                exchange: "payments.exchange",
                type: ExchangeType.Direct,
                durable: true);

            await channel.QueueDeclareAsync(
                queue: "payments.completed",
                durable: true,
                exclusive: false,
                autoDelete: false);

            await channel.QueueBindAsync(
                queue: "payments.completed",
                exchange: "payments.exchange",
                routingKey: "payment.completed");
        }
    }
}
