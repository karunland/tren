using System.Threading.Channels;
using RayTrace.Application.Interfaces;
using RayTrace.Domain.Entities;

namespace RayTrace.Infrastructure.Services;

public sealed class TelemetryQueue : ITelemetryQueue
{
    private readonly Channel<GpsRecord> _gpsChannel = Channel.CreateUnbounded<GpsRecord>();
    private readonly Channel<RailTelemetryRecord> _railChannel = Channel.CreateUnbounded<RailTelemetryRecord>();

    public ChannelReader<GpsRecord> GpsReader => _gpsChannel.Reader;
    public ChannelReader<RailTelemetryRecord> RailReader => _railChannel.Reader;

    public ValueTask EnqueueGpsAsync(GpsRecord record, CancellationToken ct = default)
        => _gpsChannel.Writer.WriteAsync(record, ct);

    public ValueTask EnqueueRailAsync(RailTelemetryRecord record, CancellationToken ct = default)
        => _railChannel.Writer.WriteAsync(record, ct);
}
