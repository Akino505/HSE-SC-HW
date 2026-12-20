using Microsoft.EntityFrameworkCore;
using Payments.Api.Application.Services;
using Payments.Api.Infrastructure.Messaging;
using Payments.Api.Infrastructure.Messaging.Consumers;
using Payments.Api.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<PaymentsDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("PaymentsDb")));

builder.Services.AddControllers();
builder.Services.AddHostedService<OutboxPublisher>();
builder.Services.AddScoped<PaymentProcessingService>();
builder.Services.AddSingleton<RabbitMqConnection>();
builder.Services.AddSingleton<RabbitMqTopology>();
builder.Services.AddHostedService<RabbitMqStartupCheck>();
builder.Services.AddHostedService<OrderCreatedConsumer>();
// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PaymentsDbContext>();
    await db.Database.MigrateAsync();
}
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();