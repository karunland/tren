using MediatR;
using RayTrace.Application.Interfaces;
using RayTrace.Domain.Entities;

namespace RayTrace.Application.Features.Rail;

public sealed record GetLatestRailQuery(int Count = 50) : IRequest<List<RailTelemetryRecord>>;

public sealed class GetLatestRailQueryHandler(ITelemetryReadRepository repository)
    : IRequestHandler<GetLatestRailQuery, List<RailTelemetryRecord>>
{
    public Task<List<RailTelemetryRecord>> Handle(GetLatestRailQuery request, CancellationToken ct)
        => repository.GetLatestRailAsync(Math.Clamp(request.Count, 1, 500), ct);
}
