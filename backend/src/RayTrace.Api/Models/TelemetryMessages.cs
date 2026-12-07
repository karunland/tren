using System.Text.Json.Serialization;

namespace RayTrace.Api.Models;

public record GpsIngestMessage(string RouterId, long MsgId, GpsPayload Payload);

public record GpsPayload(DateTimeOffset Ts, double Lat, double Lon, string Route);

public record FeatureIngestMessage(string RouterId, string UnitId, long MsgId, RailRecordPayload Payload);

public record RailRecordPayload(
    [property: JsonPropertyName("can_id")] int CanId,
    DateTimeOffset Ts,
    [property: JsonPropertyName("rail_record")] RailRecord RailRecord);

public record RailRecord
{
    [JsonPropertyName("session_id")] public long SessionId { get; init; }
    public long Sequence { get; init; }
    [JsonPropertyName("first_sample_index")] public long FirstSampleIndex { get; init; }
    [JsonPropertyName("rms_x")] public double RmsX { get; init; }
    [JsonPropertyName("rms_y")] public double RmsY { get; init; }
    [JsonPropertyName("rms_z")] public double RmsZ { get; init; }
    [JsonPropertyName("max_micro_rms_x")] public double MaxMicroRmsX { get; init; }
    [JsonPropertyName("max_micro_rms_y")] public double MaxMicroRmsY { get; init; }
    [JsonPropertyName("max_micro_rms_z")] public double MaxMicroRmsZ { get; init; }
    [JsonPropertyName("peak_raw_x")] public int PeakRawX { get; init; }
    [JsonPropertyName("peak_raw_y")] public int PeakRawY { get; init; }
    [JsonPropertyName("peak_raw_z")] public int PeakRawZ { get; init; }
    [JsonPropertyName("peak_offset_x")] public int PeakOffsetX { get; init; }
    [JsonPropertyName("peak_offset_y")] public int PeakOffsetY { get; init; }
    [JsonPropertyName("peak_offset_z")] public int PeakOffsetZ { get; init; }
    [JsonPropertyName("sample_count")] public int SampleCount { get; init; }
    public int Flags { get; init; }
}
