using Microsoft.EntityFrameworkCore;
using RayTrace.Application.DTOs;
using RayTrace.Application.Interfaces;
using RayTrace.Infrastructure.Persistence;

namespace RayTrace.Infrastructure.Repositories;

public class DefectReadRepository(RayTraceDbContext db) : IDefectReadRepository
{
    public async Task<List<DefectSummaryDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await db.Defects
            .AsNoTracking()
            .OrderByDescending(d => d.PassCount)
            .ThenByDescending(d => d.LastSeenUtc)
            .Select(d => new DefectSummaryDto(
                d.Id,
                d.ChainageM,
                d.Lat,
                d.Lon,
                d.Confidence,
                d.PassCount,
                d.FirstSeenUtc,
                d.LastSeenUtc))
            .ToListAsync(ct);
    }

    public async Task<DefectDetailDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var defect = await db.Defects
            .AsNoTracking()
            .Include(d => d.Measurements)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

        if (defect is null)
            return null;

        var measurements = defect.Measurements
            .OrderByDescending(m => m.TimestampUtc)
            .Select(m => new DefectMeasurementDto(
                m.TimestampUtc,
                m.ChainageM,
                m.RmsZ,
                m.MaxMicroRmsZ,
                m.PeakRawZ,
                m.SessionId,
                m.Sequence))
            .ToList();

        return new DefectDetailDto(
            defect.Id,
            defect.ChainageM,
            defect.Lat,
            defect.Lon,
            defect.Confidence,
            defect.PassCount,
            defect.FirstSeenUtc,
            defect.LastSeenUtc,
            measurements);
    }
}
