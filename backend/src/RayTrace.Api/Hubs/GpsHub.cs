using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using RayTrace.Api.Helper;
using RayTrace.Api.Models;
using RayTrace.Application.Interfaces;
using RayTrace.Domain.Entities;
using RayTrace.Infrastructure.Persistence;

namespace RayTrace.Api.Hubs;

public class GpsHub(
    RailLine railLine,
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
