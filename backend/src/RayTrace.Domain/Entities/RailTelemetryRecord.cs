namespace RayTrace.Domain.Entities;

public sealed class RailTelemetryRecord
{
    public long Id { get; set; }
    public string RouterId { get; set; } = "";
    public string UnitId { get; set; } = "";
    public long MsgId { get; set; }
    public int CanId { get; set; }
    public DateTimeOffset Ts { get; set; }
    public long SessionId { get; set; }
    public long Sequence { get; set; }
    public long FirstSampleIndex { get; set; }
    public double RmsX { get; set; }
    public double RmsY { get; set; }
    public double RmsZ { get; set; }
    public double MaxMicroRmsX { get; set; }
    public double MaxMicroRmsY { get; set; }
    public double MaxMicroRmsZ { get; set; }
    public int PeakRawX { get; set; }
    public int PeakRawY { get; set; }
    public int PeakRawZ { get; set; }
    public int PeakOffsetX { get; set; }
    public int PeakOffsetY { get; set; }
    public int PeakOffsetZ { get; set; }
    public int SampleCount { get; set; }
    public int Flags { get; set; }
}
