using RayTrace.Application.DTOs;
using RayTrace.Application.Interfaces;

namespace RayTrace.Infrastructure.Services;

public sealed class InMemoryTrainStateStore : ITrainStateStore
{
    private TrainStatusDto? _current;

    public void UpdateFromGps(
        DateTimeOffset timestampUtc,
        double chainageM,
        double lat,
        double lon,
        string route,
        bool isOutlier)
    {
        if (isOutlier)
            return;

        _current = new TrainStatusDto(
            timestampUtc,
            Math.Round(chainageM, 1),
            lat,
            lon,
            route);
    }

    public TrainStatusDto? GetCurrent() => _current;
}
