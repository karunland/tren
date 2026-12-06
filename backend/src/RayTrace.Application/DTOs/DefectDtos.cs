namespace RayTrace.Application.DTOs;

public record DefectSummaryDto(
    string Id,
    double ChainageM,
    double Lat,
    double Lon,
    double Confidence,
    int PassCount,
    DateTimeOffset FirstSeenUtc,
    DateTimeOffset LastSeenUtc);

public record DefectMeasurementDto(
    DateTimeOffset TimestampUtc,
    double ChainageM,
    double RmsZ,
    double MaxMicroRmsZ,
    int PeakRawZ,
    long SessionId,
    long Sequence);

public record DefectDetailDto(
    string Id,
    double ChainageM,
    double Lat,
    double Lon,
    double Confidence,
    int PassCount,
    DateTimeOffset FirstSeenUtc,
    DateTimeOffset LastSeenUtc,
    List<DefectMeasurementDto> Measurements);
