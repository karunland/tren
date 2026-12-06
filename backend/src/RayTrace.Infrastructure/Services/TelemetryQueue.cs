using System.Threading.Channels;
using RayTrace.Application.Interfaces;
using RayTrace.Domain.Entities;

namespace RayTrace.Infrastructure.Services;

public class TelemetryQueue : ITelemetryQueue
{
    private readonly Channel<GpsRecords> _gpsChannel = Channel.CreateUnbounded<GpsRecords>();
    private readonly Channel<RailTelemetry> _railChannel = Channel.CreateUnbounded<RailTelemetry>();

    public ChannelReader<GpsRecords> GpsReader => _gpsChannel.Reader;
    public ChannelReader<RailTelemetry> RailReader => _railChannel.Reader;

    public ValueTask EnqueueGpsAsync(GpsRecords record, CancellationToken ct = default)
        => _gpsChannel.Writer.WriteAsync(record, ct);

    public ValueTask EnqueueRailAsync(RailTelemetry record, CancellationToken ct = default)
        => _railChannel.Writer.WriteAsync(record, ct);
}
