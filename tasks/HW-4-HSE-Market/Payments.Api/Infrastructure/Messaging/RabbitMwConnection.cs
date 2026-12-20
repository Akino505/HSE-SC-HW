using RabbitMQ.Client;

namespace Payments.Api.Infrastructure.Messaging
{
    public class RabbitMqConnection : IAsyncDisposable
    {
        private readonly IConnection _connection;
        public RabbitMqConnection(IConfiguration configuration)
        {
            var factory = new ConnectionFactory
            {
                HostName = configuration["RabbitMQ:Host"]!,
                Port = int.Parse(configuration["RabbitMQ:Port"]!),
                UserName = configuration["RabbitMQ:Username"]!,
                Password = configuration["RabbitMQ:Password"]!
            };

            _connection = factory.CreateConnectionAsync()
                .GetAwaiter()
                .GetResult();
        }

        public async Task<IChannel> CreateChannelAsync()
        {
            return await _connection.CreateChannelAsync();
        }

        public async ValueTask DisposeAsync()
        {
            await _connection.DisposeAsync();
        }
    }
}
