namespace RayTrace.Domain.Entities;

public sealed class GpsRecord
{
    public long Id { get; set; }
    public string RouterId { get; set; } = "";
    public long MsgId { get; set; }
    public DateTimeOffset Ts { get; set; }
    public double Lat { get; set; }
    public double Lon { get; set; }
    public string Route { get; set; } = "";
    public double ChainageM { get; set; }
    public double DistanceToTrackM { get; set; }
    public bool IsOutlier { get; set; }
    public bool InTunnel { get; set; }
}
