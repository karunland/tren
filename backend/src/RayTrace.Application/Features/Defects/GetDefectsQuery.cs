using MediatR;
using RayTrace.Application.DTOs;
using RayTrace.Application.Interfaces;

namespace RayTrace.Application.Features.Defects;

public sealed record GetDefectsQuery : IRequest<List<DefectSummaryDto>>;

public sealed class GetDefectsQueryHandler(IDefectReadRepository repository)
    : IRequestHandler<GetDefectsQuery, List<DefectSummaryDto>>
{
    public Task<List<DefectSummaryDto>> Handle(GetDefectsQuery request, CancellationToken ct)
        => repository.GetAllAsync(ct);
}

public sealed record GetDefectByIdQuery(string Id) : IRequest<DefectDetailDto?>;

public sealed class GetDefectByIdQueryHandler(IDefectReadRepository repository)
    : IRequestHandler<GetDefectByIdQuery, DefectDetailDto?>
{
    public Task<DefectDetailDto?> Handle(GetDefectByIdQuery request, CancellationToken ct)
        => repository.GetByIdAsync(request.Id, ct);
}
