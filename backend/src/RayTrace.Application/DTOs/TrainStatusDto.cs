namespace RayTrace.Application.DTOs;

public record TrainStatusDto(
    DateTimeOffset TimestampUtc,
    double ChainageM,
    double Lat,
    double Lon,
    string Route);
