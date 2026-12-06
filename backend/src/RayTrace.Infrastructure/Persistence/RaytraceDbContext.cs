using Microsoft.EntityFrameworkCore;
using RayTrace.Domain.Entities;

namespace RayTrace.Infrastructure.Persistence;

public class RayTraceDbContext(DbContextOptions<RayTraceDbContext> options) : DbContext(options)
{
    public DbSet<GpsRecords> GpsRecords => Set<GpsRecords>();
    public DbSet<RailTelemetry> RailRecords => Set<RailTelemetry>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Defect> Defects => Set<Defect>();
    public DbSet<DefectMeasurement> DefectMeasurements => Set<DefectMeasurement>();
}