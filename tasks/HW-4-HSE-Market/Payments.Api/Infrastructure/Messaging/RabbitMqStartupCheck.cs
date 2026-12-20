namespace Payments.Api.Infrastructure.Messaging
{
    public class RabbitMqStartupCheck : IHostedService
    {
        private readonly RabbitMqTopology _topology;
        private readonly ILogger<RabbitMqStartupCheck> _logger;
        public RabbitMqStartupCheck(
            RabbitMqTopology topology,
            ILogger<RabbitMqStartupCheck> logger)
        {
            _topology = topology;
            _logger = logger;
        }
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await _topology.InitializeAsync();

            _logger.LogInformation(
                "RabbitMQ connection and topology initialized successfully!");
        }
        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
