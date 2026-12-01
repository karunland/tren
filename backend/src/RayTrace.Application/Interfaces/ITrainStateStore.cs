using RayTrace.Application.DTOs;

namespace RayTrace.Application.Interfaces;

public interface ITrainStateStore
{
    void UpdateFromGps(
        DateTimeOffset timestampUtc,
        double chainageM,
        double lat,
        double lon,
        string route,
        bool isOutlier);

    TrainStatusDto? GetCurrent();
}
