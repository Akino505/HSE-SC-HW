using AnalyzeService.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text.Json;

namespace AnalyzeService.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<BuildReport> BuildReports { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var detailsConverter = new ValueConverter<List<string>, string>(
            v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
            v => JsonSerializer.Deserialize<List<string>>(
                v, (JsonSerializerOptions?)null) ?? new List<string>());
        modelBuilder.Entity<BuildReport>()
            .Property(report => report.Details)
            .HasConversion(detailsConverter);
    }
}