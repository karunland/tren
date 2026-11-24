using Microsoft.AspNetCore.SignalR;
using RayTrace.Api.Helper;
using RayTrace.Api.Models;

namespace RayTrace.Api.Hubs;

public sealed class GpsTelemetryHub(RailLine railLine, ConsoleUi ui) : Hub
{
    public override Task OnConnectedAsync()
    {
        var routerId = Context.GetHttpContext()?.Request.Query["routerId"].ToString();
        ui.Event(DateTime.UtcNow.ToString("HH:mm:ss"), $"gps baglandi {routerId}");
        return base.OnConnectedAsync();
    }

    public Task Ingest(GpsIngestMessage message)
    {
        if (message?.Payload is null)
            throw new HubException("gecersiz gps verisi");

        var payload = message.Payload;
        var match = railLine.Match(payload.Lat, payload.Lon, payload.Route);
        var flags = string.Concat(
            match.InTunnel ? " [TÜNEL]" : "",
            match.IsOutlier ? " [OUTLIER]" : "");

        ui.Status(
            $"gps #{message.MsgId} | {payload.Ts} | {match.LocationText} | km={match.ChainageM / 1000.0:0.00} | sapma={match.DistanceToTrackM:0.0}m{flags} | {payload.Route}");

        return Task.CompletedTask;
    }
}

public sealed class FeatureTelemetryHub(ConsoleUi ui) : Hub
{
    public override Task OnConnectedAsync()
    {
        var routerId = Context.GetHttpContext()?.Request.Query["routerId"].ToString();
        ui.Event(DateTime.UtcNow.ToString("HH:mm:ss"), $"rail baglandi {routerId}");
        return base.OnConnectedAsync();
    }

    public Task Ingest(FeatureIngestMessage message)
    {
        if (message?.Payload?.RailRecord is null)
            throw new HubException("gecersiz rail kaydi");

        var r = message.Payload.RailRecord;
        ui.Event(
            message.Payload.Ts,
            $"[ray verisi] #{message.MsgId} | sess={r.SessionId} seq={r.Sequence} | rms_z={r.RmsZ} peak_z={r.PeakRawZ}");
        return Task.CompletedTask;
    }
}
