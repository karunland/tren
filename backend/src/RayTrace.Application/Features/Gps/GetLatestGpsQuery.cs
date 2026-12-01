using MediatR;
using RayTrace.Application.Interfaces;
using RayTrace.Domain.Entities;

namespace RayTrace.Application.Features.Gps;

public sealed record GetLatestGpsQuery(int Count = 50) : IRequest<List<GpsRecord>>;

public sealed class GetLatestGpsQueryHandler(ITelemetryReadRepository repository)
    : IRequestHandler<GetLatestGpsQuery, List<GpsRecord>>
{
    public Task<List<GpsRecord>> Handle(GetLatestGpsQuery request, CancellationToken ct)
        => repository.GetLatestGpsAsync(Math.Clamp(request.Count, 1, 500), ct);
}
