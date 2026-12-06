using RayTrace.Domain.Entities;

namespace RayTrace.Application.Interfaces;

public interface ITelemetryReadRepository
{
    Task<List<GpsRecords>> GetLatestGpsAsync(int count, CancellationToken ct);
    Task<List<RailTelemetry>> GetLatestRailAsync(int count, CancellationToken ct);
}
