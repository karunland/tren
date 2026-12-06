namespace RayTrace.Domain.Entities;

public class Defect
{
    public int Id { get; set; }
    public double ChainageM { get; set; }
    public double Lat { get; set; }
    public double Lon { get; set; }
    public double Confidence { get; set; }
    public int PassCount { get; set; }
    public DateTimeOffset FirstSeenUtc { get; set; }
    public DateTimeOffset LastSeenUtc { get; set; }

    public List<DefectMeasurement> Measurements { get; set; } = [];
}

public class DefectMeasurement
{
    public int Id { get; set; }
    public int DefectId { get; set; }
    public DateTimeOffset TimestampUtc { get; set; }
    public double ChainageM { get; set; }
    public double RmsZ { get; set; }
    public double MaxMicroRmsZ { get; set; }
    public int PeakRawZ { get; set; }
    public long SessionId { get; set; }
    public long Sequence { get; set; }

    public Defect Defect { get; set; } = null!;
}
