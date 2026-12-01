using MediatR;
using RayTrace.Application.Interfaces;
using RayTrace.Domain.Entities;

namespace RayTrace.Application.Features.Rail;

public sealed record GetLatestRailQuery(int Count = 50) : IRequest<List<RailTelemetry>>;

public sealed class GetLatestRailQueryHandler(ITelemetryReadRepository repository)
    : IRequestHandler<GetLatestRailQuery, List<RailTelemetry>>
{
    public Task<List<RailTelemetry>> Handle(GetLatestRailQuery request, CancellationToken ct)
        => repository.GetLatestRailAsync(Math.Clamp(request.Count, 1, 500), ct);
}
