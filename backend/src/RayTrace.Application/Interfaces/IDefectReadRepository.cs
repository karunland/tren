using RayTrace.Application.DTOs;

namespace RayTrace.Application.Interfaces;

public interface IDefectReadRepository
{
    Task<List<DefectSummaryDto>> GetAllAsync(CancellationToken ct = default);
    Task<DefectDetailDto?> GetByIdAsync(int id, CancellationToken ct = default);
}
