using Microsoft.EntityFrameworkCore;
using RayTrace.Domain.Entities;
namespace RayTrace.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<GpsRecord> GpsRecords => Set<GpsRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GpsRecord>(e =>
        {
            e.HasIndex(x => new { x.RouterId, x.MsgId }).IsUnique();
            e.HasIndex(x => x.Ts);
        });
    }
}