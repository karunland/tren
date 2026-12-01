using System.Threading.Channels;
using Microsoft.EntityFrameworkCore;
using RayTrace.Domain.Entities;
using RayTrace.Infrastructure.Persistence;
using RayTrace.Infrastructure.Services;

namespace RayTrace.Api.Workers;

public sealed class TelemetryBatchWriterWorker(
    TelemetryQueue queue,
    IServiceScopeFactory scopeFactory,
    ILogger<TelemetryBatchWriterWorker> logger) : BackgroundService
{
    private const int ChunkSize = 50;
    private static readonly TimeSpan FlushInterval = TimeSpan.FromSeconds(2);

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        return Task.WhenAll(
            ProcessChannelAsync(queue.GpsReader, SaveGpsChunkAsync, stoppingToken),
            ProcessChannelAsync(queue.RailReader, SaveRailChunkAsync, stoppingToken));
    }

    private async Task ProcessChannelAsync<T>(
        ChannelReader<T> reader,
        Func<List<T>, Task> saveChunk,
        CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(FlushInterval);
        var buffer = new List<T>(ChunkSize);

        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try
                {
                    while (buffer.Count < ChunkSize && reader.TryRead(out var item))
                    {
                        buffer.Add(item);
                    }

                    if (buffer.Count > 0)
                    {
                        await saveChunk(buffer);
                        buffer.Clear();
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Chunk DB yazma hatasi ({Type})", typeof(T).Name);
                    buffer.Clear();
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Uygulama kapanıyor -> normal çıkış
        }
    }

    private async Task SaveGpsChunkAsync(List<GpsRecord> chunk)
    {
        using var scope = scopeFactory.CreateScope();
        var rayTraceDb = scope.ServiceProvider.GetRequiredService<RayTraceDbContext>();

        var unique = chunk.DistinctBy(x => (x.RouterId, x.MsgId)).ToList();

        var msgIds = unique.Select(x => x.MsgId).ToList();
        var existing = await rayTraceDb.GpsRecords
            .Where(x => msgIds.Contains(x.MsgId))
            .Select(x => new { x.RouterId, x.MsgId })
            .ToListAsync();

        var existingSet = existing.Select(x => (x.RouterId, x.MsgId)).ToHashSet();
        var toInsert = unique.Where(x => !existingSet.Contains((x.RouterId, x.MsgId))).ToList();

        if (toInsert.Count == 0) return;

        rayTraceDb.GpsRecords.AddRange(toInsert);
        await rayTraceDb.SaveChangesAsync();
    }

    private async Task SaveRailChunkAsync(List<RailTelemetry> chunk)
    {
        using var scope = scopeFactory.CreateScope();
        var rayTraceDb = scope.ServiceProvider.GetRequiredService<RayTraceDbContext>();

        var unique = chunk.DistinctBy(x => (x.RouterId, x.MsgId)).ToList();


        var msgIds = unique.Select(x => x.MsgId).ToList();
        var existing = await rayTraceDb.RailRecords
            .Where(x => msgIds.Contains(x.MsgId))
            .Select(x => new { x.RouterId, x.MsgId })
            .ToListAsync();

        var existingSet = existing.Select(x => (x.RouterId, x.MsgId)).ToHashSet();
        var toInsert = unique.Where(x => !existingSet.Contains((x.RouterId, x.MsgId))).ToList();

        if (toInsert.Count == 0) return;

        rayTraceDb.RailRecords.AddRange(toInsert);
        await rayTraceDb.SaveChangesAsync();
    }
}
