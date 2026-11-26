using Microsoft.EntityFrameworkCore;
using RayTrace.Domain.Entities;

namespace RayTrace.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<GpsRecord> GpsRecords => Set<GpsRecord>();
    public DbSet<RailTelemetryRecord> RailRecords => Set<RailTelemetryRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GpsRecord>(e =>
        {
            e.ToTable("gps_records");
            e.HasIndex(x => new { x.RouterId, x.MsgId }).IsUnique();
            e.HasIndex(x => x.Ts);
        });

        modelBuilder.Entity<RailTelemetryRecord>(e =>
        {
            e.ToTable("rail_records");
            e.HasIndex(x => new { x.RouterId, x.MsgId }).IsUnique();
            e.HasIndex(x => x.Ts);
        });
    }
}