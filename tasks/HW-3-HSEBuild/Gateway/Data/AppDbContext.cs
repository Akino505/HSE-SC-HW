using Gateway.Models;
using Microsoft.EntityFrameworkCore;
namespace Gateway.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Submission> Submissions { get; set; }
}
