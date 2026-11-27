using RayTrace.Domain.Entities;

namespace RayTrace.Application.Interfaces;

public interface ITelemetryQueue
{
    ValueTask EnqueueGpsAsync(GpsRecord record, CancellationToken ct = default);
    ValueTask EnqueueRailAsync(RailTelemetryRecord record, CancellationToken ct = default);
}
