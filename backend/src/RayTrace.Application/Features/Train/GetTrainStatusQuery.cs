using MediatR;
using RayTrace.Application.DTOs;
using RayTrace.Application.Interfaces;

namespace RayTrace.Application.Features.Train;

public sealed record GetTrainStatusQuery : IRequest<TrainStatusDto?>;

public sealed class GetTrainStatusQueryHandler(ITrainStateStore trainState)
    : IRequestHandler<GetTrainStatusQuery, TrainStatusDto?>
{
    public Task<TrainStatusDto?> Handle(GetTrainStatusQuery request, CancellationToken ct)
        => Task.FromResult(trainState.GetCurrent());
}
