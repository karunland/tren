namespace RayTrace.Application.DTOs;

public sealed record DefectSummaryDto(
    string Id,
    double ChainageM,
    double Lat,
    double Lon,
    double Confidence,
    int PassCount,
    DateTimeOffset FirstSeenUtc,
    DateTimeOffset LastSeenUtc);

public sealed record DefectMeasurementDto(
    DateTimeOffset TimestampUtc,
    double ChainageM,
    double RmsZ,
    double MaxMicroRmsZ,
    int PeakRawZ,
    long SessionId,
    long Sequence);

public sealed record DefectDetailDto(
    string Id,
    double ChainageM,
    double Lat,
    double Lon,
    double Confidence,
    int PassCount,
    DateTimeOffset FirstSeenUtc,
    DateTimeOffset LastSeenUtc,
    List<DefectMeasurementDto> Measurements);
