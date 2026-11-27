using System.Threading.Channels;
using Microsoft.EntityFrameworkCore;
using RayTrace.Domain.Entities;
using RayTrace.Infrastructure.Persistence;
using RayTrace.Infrastructure.Services;

namespace RayTrace.Api.Workers;

public sealed class TelemetryBatchWriterWorker(
    TelemetryQueue queue,
    IDbContextFactory<AppDbContext> dbFactory,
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
        Func<List<T>, CancellationToken, Task> saveChunk,
        CancellationToken ct)
    {
        var buffer = new List<T>(ChunkSize);

        while (!ct.IsCancellationRequested)
        {
            try
            {
                if (!await reader.WaitToReadAsync(ct))
                    break;

                using var timer = CancellationTokenSource.CreateLinkedTokenSource(ct);
                timer.CancelAfter(FlushInterval);

                while (buffer.Count < ChunkSize)
                {
                    var item = await reader.ReadAsync(timer.Token);
                    buffer.Add(item);
                }

                if (buffer.Count > 0)
                {
                    await saveChunk(buffer, ct);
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

    private async Task SaveGpsChunkAsync(List<GpsRecord> chunk, CancellationToken ct)
    {
        var unique = chunk.DistinctBy(x => (x.RouterId, x.MsgId)).ToList();

        await using var db = await dbFactory.CreateDbContextAsync(ct);

        var msgIds = unique.Select(x => x.MsgId).ToList();
        var existing = await db.GpsRecords
            .Where(x => msgIds.Contains(x.MsgId))
            .Select(x => new { x.RouterId, x.MsgId })
            .ToListAsync(ct);

        var existingSet = existing.Select(x => (x.RouterId, x.MsgId)).ToHashSet();
        var toInsert = unique.Where(x => !existingSet.Contains((x.RouterId, x.MsgId))).ToList();

        if (toInsert.Count == 0) return;

        db.GpsRecords.AddRange(toInsert);
        await db.SaveChangesAsync(ct);
    }

    private async Task SaveRailChunkAsync(List<RailTelemetryRecord> chunk, CancellationToken ct)
    {
        var unique = chunk.DistinctBy(x => (x.RouterId, x.MsgId)).ToList();

        await using var db = await dbFactory.CreateDbContextAsync(ct);

        var msgIds = unique.Select(x => x.MsgId).ToList();
        var existing = await db.RailRecords
            .Where(x => msgIds.Contains(x.MsgId))
            .Select(x => new { x.RouterId, x.MsgId })
            .ToListAsync(ct);

        var existingSet = existing.Select(x => (x.RouterId, x.MsgId)).ToHashSet();
        var toInsert = unique.Where(x => !existingSet.Contains((x.RouterId, x.MsgId))).ToList();

        if (toInsert.Count == 0) return;

        db.RailRecords.AddRange(toInsert);
        await db.SaveChangesAsync(ct);
    }
}
