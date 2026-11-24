namespace RayTrace.Api.Data;

public class MarmarayInfos
{
    public string Name { get; set; } = string.Empty;
    public string Ref { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public string Attribution { get; set; } = string.Empty;
    public double LengthM { get; set; }
    public List<List<double>> Track { get; set; } = [];
    public List<Station> Stations { get; set; } = [];
    public List<Tunnel> Tunnels { get; set; } = [];
}

public class Station
{
    public string Name { get; set; } = string.Empty;
    public double ChainageM { get; set; }
    public double Lat { get; set; }
    public double Lon { get; set; }
    public double OffsetFromTrackM { get; set; }
}

public class Tunnel
{
    public double FromM { get; set; }
    public double ToM { get; set; }
}
