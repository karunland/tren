using RayTrace.Application.DTOs;

namespace RayTrace.Application.Interfaces;

public interface IDefectReadRepository
{
    Task<List<DefectSummaryDto>> GetAllAsync(CancellationToken ct = default);
    Task<DefectDetailDto?> GetByIdAsync(string id, CancellationToken ct = default);
}
