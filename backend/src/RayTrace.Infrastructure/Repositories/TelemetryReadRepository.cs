using Microsoft.EntityFrameworkCore;
using RayTrace.Application.Interfaces;
using RayTrace.Domain.Entities;
using RayTrace.Infrastructure.Persistence;

namespace RayTrace.Infrastructure.Repositories;

public sealed class TelemetryReadRepository(RayTraceDbContext db)
    : ITelemetryReadRepository
{
    public Task<List<GpsRecord>> GetLatestGpsAsync(int count, CancellationToken ct)
    {
        return db.GpsRecords
            .AsNoTracking()
            .OrderByDescending(x => x.Ts)
            .Take(count)
            .ToListAsync(ct);
    }

    public Task<List<RailTelemetry>> GetLatestRailAsync(int count, CancellationToken ct)
    {
        return db.RailRecords
            .AsNoTracking()
            .OrderByDescending(x => x.Ts)
            .Take(count)
            .ToListAsync(ct);
    }
}
