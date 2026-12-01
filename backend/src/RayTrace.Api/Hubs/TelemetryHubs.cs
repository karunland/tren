using Microsoft.AspNetCore.SignalR;
using RayTrace.Api.Helper;
using RayTrace.Api.Models;
using RayTrace.Application.Interfaces;
using RayTrace.Domain.Entities;

namespace RayTrace.Api.Hubs;

public sealed class GpsHub(
    RailLine railLine,
    ConsoleUi ui,
    IHubContext<DashboardHub> dashboard,
    ITelemetryQueue telemetryQueue,
    ITrainStateStore trainState,
    ILogger<GpsHub> logger) : Hub
{
    public override Task OnConnectedAsync()
    {
        var routerId = Context.GetHttpContext()?.Request.Query["routerId"].ToString();
        logger.LogInformation("GPS bağlantısı açıldı: {RouterId} ({ConnectionId})", routerId, Context.ConnectionId);
        ui.Event(DateTime.UtcNow.ToString("HH:mm:ss"), $"gps baglandi {routerId}");
        return base.OnConnectedAsync();
    }

    public async Task Ingest(GpsIngestMessage message)
    {
        if (message?.Payload is null)
        {
            logger.LogWarning("Geçersiz GPS verisi alındı ({ConnectionId})", Context.ConnectionId);
            throw new HubException("gecersiz gps verisi");
        }

        var payload = message.Payload;
        var ts = DateTimeOffset.Parse(payload.Ts);
        var match = railLine.Match(payload.Lat, payload.Lon, payload.Route);
        var flags = $"{(match.InTunnel ? " [TÜNEL]" : "")} {(match.IsOutlier ? " [OUTLIER]" : "")}";

        trainState.UpdateFromGps(
            ts,
            match.ChainageM,
            payload.Lat,
            payload.Lon,
            payload.Route,
            match.IsOutlier);

        await telemetryQueue.EnqueueGpsAsync(new GpsRecord
        {
            RouterId = message.RouterId,
            MsgId = message.MsgId,
            Ts = ts,
            Lat = payload.Lat,
            Lon = payload.Lon,
            Route = payload.Route,
            ChainageM = Math.Round(match.ChainageM, 2),
            DistanceToTrackM = Math.Round(match.DistanceToTrackM, 2),
            IsOutlier = match.IsOutlier,
            InTunnel = match.InTunnel
        });

        await dashboard.Clients.All.SendAsync("GpsUpdated", new
        {
            message.MsgId,
            payload.Ts,
            payload.Lat,
            payload.Lon,
            payload.Route,
            match.ChainageM,
            match.LocationText,
            match.InTunnel,
            match.IsOutlier
        });

        ui.Status(
            $"gps #{message.MsgId} | {payload.Ts} | {match.LocationText} | km={match.ChainageM / 1000.0:0.00}| {payload.Route}");
    }
}

public sealed class TelemetryHub(
    ConsoleUi ui,
    IHubContext<DashboardHub> dashboard,
    ITelemetryQueue telemetryQueue,
    ILogger<TelemetryHub> logger) : Hub
{
    public override Task OnConnectedAsync()
    {
        var routerId = Context.GetHttpContext()?.Request.Query["routerId"].ToString();
        logger.LogInformation("Rail telemetri bağlantısı açıldı: {RouterId} ({ConnectionId})", routerId, Context.ConnectionId);
        ui.Event(DateTime.UtcNow.AddHours(3).ToString("HH:mm:ss"), $"rail baglandi {routerId}");
        return base.OnConnectedAsync();
    }

    public async Task Ingest(FeatureIngestMessage message)
    {
        if (message?.Payload?.RailRecord is null)
        {
            logger.LogWarning("Geçersiz rail kaydı alındı ({ConnectionId})", Context.ConnectionId);
            throw new HubException("gecersiz rail kaydi");
        }

        var payload = message.Payload;
        var r = payload.RailRecord;

        await telemetryQueue.EnqueueRailAsync(new RailTelemetry
        {
            RouterId = message.RouterId,
            UnitId = message.UnitId,
            MsgId = message.MsgId,
            CanId = payload.CanId,
            Ts = DateTimeOffset.Parse(payload.Ts),
            SessionId = r.SessionId,
            Sequence = r.Sequence,
            FirstSampleIndex = r.FirstSampleIndex,
            RmsX = r.RmsX,
            RmsY = r.RmsY,
            RmsZ = r.RmsZ,
            MaxMicroRmsX = r.MaxMicroRmsX,
            MaxMicroRmsY = r.MaxMicroRmsY,
            MaxMicroRmsZ = r.MaxMicroRmsZ,
            PeakRawX = r.PeakRawX,
            PeakRawY = r.PeakRawY,
            PeakRawZ = r.PeakRawZ,
            PeakOffsetX = r.PeakOffsetX,
            PeakOffsetY = r.PeakOffsetY,
            PeakOffsetZ = r.PeakOffsetZ,
            SampleCount = r.SampleCount,
            Flags = r.Flags
        });

        // ui.Event(
        //     payload.Ts,
        //     $"[ray verisi] #{message.MsgId} | sess={r.SessionId} seq={r.Sequence} | rms_z={r.RmsZ} peak_z={r.PeakRawZ}");

        await dashboard.Clients.All.SendAsync("TelemetryUpdated", new
        {
            message.MsgId,
            r.SessionId,
            r.Sequence,
            r.RmsZ,
            r.PeakRawZ,
        });
    }
}
