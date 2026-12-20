namespace Orders.Api.Infrastructure.Messaging
{
    public class RabbitMqStartupCheck : IHostedService
    {
        private readonly RabbitMqTopology _topology;
        public RabbitMqStartupCheck(RabbitMqTopology topology)
        {
            _topology = topology;
        }
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await _topology.InitializeAsync();
        }
        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
