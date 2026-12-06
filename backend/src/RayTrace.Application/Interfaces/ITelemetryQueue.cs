using RayTrace.Domain.Entities;

namespace RayTrace.Application.Interfaces;

public interface ITelemetryQueue
{
    ValueTask EnqueueGpsAsync(GpsRecords record, CancellationToken ct = default);
    ValueTask EnqueueRailAsync(RailTelemetry record, CancellationToken ct = default);
}
