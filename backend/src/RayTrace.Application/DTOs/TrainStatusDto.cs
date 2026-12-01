namespace RayTrace.Application.DTOs;

public sealed record TrainStatusDto(
    DateTimeOffset TimestampUtc,
    double ChainageM,
    double Lat,
    double Lon,
    string Route);
