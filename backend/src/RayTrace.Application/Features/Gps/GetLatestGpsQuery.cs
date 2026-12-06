using MediatR;
using RayTrace.Application.Interfaces;
using RayTrace.Domain.Entities;

namespace RayTrace.Application.Features.Gps;

public record GetLatestGpsQuery(int Count = 50) : IRequest<List<GpsRecords>>;

public class GetLatestGpsQueryHandler(ITelemetryReadRepository repository)
    : IRequestHandler<GetLatestGpsQuery, List<GpsRecords>>
{
    public Task<List<GpsRecords>> Handle(GetLatestGpsQuery request, CancellationToken ct)
        => repository.GetLatestGpsAsync(Math.Clamp(request.Count, 1, 500), ct);
}
