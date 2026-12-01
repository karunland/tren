using RayTrace.Application.DTOs;
using RayTrace.Application.Interfaces;

namespace RayTrace.Infrastructure.Repositories;

public sealed class InMemoryDefectReadRepository : IDefectReadRepository
{
    public Task<List<DefectSummaryDto>> GetAllAsync(CancellationToken ct = default)
        => Task.FromResult(new List<DefectSummaryDto>());

    public Task<DefectDetailDto?> GetByIdAsync(string id, CancellationToken ct = default)
        => Task.FromResult<DefectDetailDto?>(null);
}
