using Gateway.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient<
    IStoreServiceClient,
    StoreServiceClient
>(client =>
{
    var baseUrl = builder.Configuration[
        "StoreService:BaseUrl"
    ];

    client.BaseAddress = new Uri(baseUrl!);
});
// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
