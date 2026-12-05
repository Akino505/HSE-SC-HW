using Gateway.Data;
using Gateway.Services;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient<IStoreServiceClient, StoreServiceClient>(client =>
{
    var baseUrl = builder.Configuration["StoreService:BaseUrl"];
    client.BaseAddress = new Uri(baseUrl!);
});
builder.Services.AddHttpClient<IAnalyzeServiceClient, AnalyzeServiceClient>(client =>
{
    var baseUrl = builder.Configuration["AnalyzeService:BaseUrl"];
    client.BaseAddress = new Uri(baseUrl!);
});
// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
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
