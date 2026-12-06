using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using RayTrace.Api.Helper;
using RayTrace.Api.Models;
using RayTrace.Application.Interfaces;
using RayTrace.Domain.Entities;
using RayTrace.Infrastructure.Persistence;

namespace RayTrace.Api.Hubs;

public class TelemetryHub(
    RailLine railLine,
    ConsoleUi ui,
    IHubContext<DashboardHub> dashboard,
    ITelemetryQueue telemetryQueue,
    ITrainStateStore trainState,
    IServiceScopeFactory scopeFactory,
    ILogger<TelemetryHub> logger) : Hub
{
    private const double SensorOffsetM = 47.5;
    private const double ClusterRadiusM = 80.0;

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
        var ts = DateTimeOffset.Parse(payload.Ts);

        await telemetryQueue.EnqueueRailAsync(new RailTelemetry
        {
            RouterId = message.RouterId,
            UnitId = message.UnitId,
            MsgId = message.MsgId,
            CanId = payload.CanId,
            Ts = ts,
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

        await dashboard.Clients.All.SendAsync("TelemetryUpdated", new
        {
            message.MsgId,
            r.SessionId,
            r.Sequence,
            r.RmsZ,
            r.PeakRawZ,
        });

        await DetectAndSaveDefectAsync(ts, r);
    }

    private async Task DetectAndSaveDefectAsync(DateTimeOffset recordTs, RailRecord r)
    {
        if (r.RmsZ <= 0)
            return;

        bool isClipped = (r.Flags & 1) == 1;
        double microRatio = r.MaxMicroRmsZ / r.RmsZ;
        double peakRatio = (r.PeakRawZ / 2048.0) / r.RmsZ;

        bool isSpike = isClipped || (microRatio > 1.8 && peakRatio > 6.5);
        if (!isSpike)
            return;

        var currentTrain = trainState.GetCurrent();
        if (currentTrain is null)
            return;

        double defectChainageM = Math.Round(Math.Max(0, currentTrain.ChainageM - SensorOffsetM), 1);
        var pos = railLine.PositionAt(defectChainageM);
        var impactTs = recordTs.AddMilliseconds(r.PeakOffsetZ);

        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<RayTraceDbContext>();

        // 100 metre civarinda kusur varsa ona ekle, yoksa yeni ac
        var defect = await db.Defects
            .FirstOrDefaultAsync(d => Math.Abs(d.ChainageM - defectChainageM) <= ClusterRadiusM);

        if (defect is null)
        {
            defect = new Defect
            {
                ChainageM = defectChainageM,
                Lat = pos.Lat,
                Lon = pos.Lon,
                PassCount = 1,
                Confidence = 0.33,
                FirstSeenUtc = impactTs,
                LastSeenUtc = impactTs
            };
            db.Defects.Add(defect);
        }
        else
        {
            defect.PassCount++;
            defect.ChainageM = Math.Round((defect.ChainageM + defectChainageM) / 2.0, 1);
            var updatedPos = railLine.PositionAt(defect.ChainageM);
            defect.Lat = updatedPos.Lat;
            defect.Lon = updatedPos.Lon;
            defect.LastSeenUtc = impactTs;
            defect.Confidence = defect.PassCount >= 3 ? 1.0 : 0.66;
        }

        defect.Measurements.Add(new DefectMeasurement
        {
            TimestampUtc = impactTs,
            ChainageM = defectChainageM,
            RmsZ = r.RmsZ,
            MaxMicroRmsZ = r.MaxMicroRmsZ,
            PeakRawZ = r.PeakRawZ,
            SessionId = r.SessionId,
            Sequence = r.Sequence
        });

        await db.SaveChangesAsync();

        logger.LogWarning(
            "Ray kusuru kaydedildi: id={DefectId} km={Km:0.00} pass={PassCount} peakZ={PeakRawZ}",
            defect.Id, defect.ChainageM / 1000.0, defect.PassCount, r.PeakRawZ);

        await dashboard.Clients.All.SendAsync("DefectUpdated", new
        {
            id = defect.Id,
            chainageM = defect.ChainageM,
            lat = defect.Lat,
            lon = defect.Lon,
            confidence = defect.Confidence,
            passCount = defect.PassCount,
            firstSeenUtc = defect.FirstSeenUtc,
            lastSeenUtc = defect.LastSeenUtc
        });
    }
}