using RayTrace.Api.Data;

namespace RayTrace.Api.Helper;

public readonly record struct GeoPoint(double Lat, double Lon);

public sealed record RailStation(string Name, double ChainageM);

public sealed record TunnelSection(double FromM, double ToM)
{
    public bool Contains(double chainageM) => chainageM >= FromM && chainageM <= ToM;
}

public sealed record TrackMatchResult(
    double ChainageM,
    double DistanceToTrackM,
    bool IsOutlier,
    bool InTunnel,
    string? AtStation,
    string FromStation,
    string ToStation,
    double NearestStationDistanceM,
    double ProgressPercent)
{
    public string LocationText => AtStation is not null
        ? $"İstasyonda: {AtStation}"
        : $"{FromStation} -> {ToStation} (%{ProgressPercent:0})";
}

public sealed class RailLine
{
    private const double EarthRadiusM = 6371008.8;

    private readonly double[] _chainage;
    private readonly double[] _lat;
    private readonly double[] _lon;

    private RailLine(string attribution, double[] lat, double[] lon, IReadOnlyList<RailStation> stations,
        IReadOnlyList<TunnelSection> tunnels)
    {
        Attribution = attribution;
        _lat = lat;
        _lon = lon;
        _chainage = new double[lat.Length];
        for (int i = 1; i < lat.Length; i++)
        {
            _chainage[i] = _chainage[i - 1] + Haversine(new GeoPoint(lat[i - 1], lon[i - 1]), new GeoPoint(lat[i], lon[i]));
        }

        Stations = stations;
        Tunnels = tunnels;
    }

    public static RailLine FromMarmarayInfos(MarmarayInfos infos)
    {
        if (infos.Track.Count < 2 || infos.Stations.Count < 2)
        {
            throw new InvalidDataException("Hat verisinde yeterli track veya istasyon yok.");
        }

        double[] lat = infos.Track.Select(p => p[0]).ToArray();
        double[] lon = infos.Track.Select(p => p[1]).ToArray();
        List<RailStation> stations = infos.Stations
            .OrderBy(s => s.ChainageM)
            .Select(s => new RailStation(s.Name, s.ChainageM))
            .ToList();
        List<TunnelSection> tunnels = infos.Tunnels
            .Select(t => new TunnelSection(t.FromM, t.ToM))
            .ToList();

        return new RailLine(infos.Attribution, lat, lon, stations, tunnels);
    }

    public string Attribution { get; }
    public double LengthM => _chainage[^1];
    public IReadOnlyList<RailStation> Stations { get; }
    public IReadOnlyList<TunnelSection> Tunnels { get; }

    public TrackMatchResult Match(
        double lat,
        double lon,
        string? route = null,
        double stationThresholdM = 120.0,
        double outlierThresholdM = 35.0)
    {
        const double metersPerDegLat = 111_320.0;
        double metersPerDegLon = metersPerDegLat * Math.Cos(lat * Math.PI / 180.0);

        int bestIdx = 0;
        double bestT = 0;
        double bestDistSq = double.MaxValue;

        for (int i = 0; i < _lat.Length - 1; i++)
        {
            double ax = (_lon[i] - lon) * metersPerDegLon;
            double ay = (_lat[i] - lat) * metersPerDegLat;
            double bx = (_lon[i + 1] - lon) * metersPerDegLon;
            double by = (_lat[i + 1] - lat) * metersPerDegLat;

            double abx = bx - ax;
            double aby = by - ay;
            double abLenSq = (abx * abx) + (aby * aby);

            double t = abLenSq <= 0 ? 0 : Math.Clamp(-((ax * abx) + (ay * aby)) / abLenSq, 0.0, 1.0);
            double px = ax + (t * abx);
            double py = ay + (t * aby);
            double distSq = (px * px) + (py * py);

            if (distSq < bestDistSq)
            {
                bestDistSq = distSq;
                bestIdx = i;
                bestT = t;
            }
        }

        double projLat = _lat[bestIdx] + (bestT * (_lat[bestIdx + 1] - _lat[bestIdx]));
        double projLon = _lon[bestIdx] + (bestT * (_lon[bestIdx + 1] - _lon[bestIdx]));
        double distanceToTrackM = Haversine(new GeoPoint(lat, lon), new GeoPoint(projLat, projLon));
        double chainageM = _chainage[bestIdx] + (bestT * (_chainage[bestIdx + 1] - _chainage[bestIdx]));

        // En yakın istasyon ve içinde bulunduğu istasyon aralığını bul
        RailStation nearest = Stations[0];
        double nearestDist = Math.Abs(chainageM - nearest.ChainageM);
        for (int i = 1; i < Stations.Count; i++)
        {
            double d = Math.Abs(chainageM - Stations[i].ChainageM);
            if (d < nearestDist)
            {
                nearestDist = d;
                nearest = Stations[i];
            }
        }

        RailStation lowStation = Stations[0];
        RailStation highStation = Stations[^1];
        for (int i = 0; i < Stations.Count - 1; i++)
        {
            if (chainageM >= Stations[i].ChainageM && chainageM <= Stations[i + 1].ChainageM)
            {
                lowStation = Stations[i];
                highStation = Stations[i + 1];
                break;
            }
        }

        bool towardsHalkali = route is not null &&
            route.Contains("Gebze - Halkalı", StringComparison.OrdinalIgnoreCase);

        string fromStation = towardsHalkali ? highStation.Name : lowStation.Name;
        string toStation = towardsHalkali ? lowStation.Name : highStation.Name;

        double segSpan = highStation.ChainageM - lowStation.ChainageM;
        double rawRatio = segSpan <= 0 ? 0 : Math.Clamp((chainageM - lowStation.ChainageM) / segSpan, 0.0, 1.0);
        double progressPercent = (towardsHalkali ? 1.0 - rawRatio : rawRatio) * 100.0;

        string? atStation = nearestDist <= stationThresholdM ? nearest.Name : null;

        return new TrackMatchResult(
            ChainageM: chainageM,
            DistanceToTrackM: distanceToTrackM,
            IsOutlier: distanceToTrackM > outlierThresholdM,
            InTunnel: InTunnel(chainageM),
            AtStation: atStation,
            FromStation: fromStation,
            ToStation: toStation,
            NearestStationDistanceM: nearestDist,
            ProgressPercent: progressPercent);
    }

    public GeoPoint PositionAt(double chainageM)
    {
        double s = Math.Clamp(chainageM, 0, LengthM);
        int hi = Array.BinarySearch(_chainage, s);
        if (hi >= 0)
        {
            return new GeoPoint(_lat[hi], _lon[hi]);
        }

        hi = ~hi;
        int lo = hi - 1;
        double span = _chainage[hi] - _chainage[lo];
        double t = span <= 0 ? 0 : (s - _chainage[lo]) / span;
        return new GeoPoint(_lat[lo] + (t * (_lat[hi] - _lat[lo])), _lon[lo] + (t * (_lon[hi] - _lon[lo])));
    }

    public bool InTunnel(double chainageM) => Tunnels.Any(t => t.Contains(chainageM));

    public static GeoPoint Offset(GeoPoint p, double northM, double eastM)
    {
        double dLat = northM / EarthRadiusM * (180 / Math.PI);
        double dLon = eastM / (EarthRadiusM * Math.Cos(p.Lat * Math.PI / 180)) * (180 / Math.PI);
        return new GeoPoint(p.Lat + dLat, p.Lon + dLon);
    }

    public static double Haversine(GeoPoint a, GeoPoint b)
    {
        double p1 = a.Lat * Math.PI / 180;
        double p2 = b.Lat * Math.PI / 180;
        double dp = p2 - p1;
        double dl = (b.Lon - a.Lon) * Math.PI / 180;
        double h = (Math.Sin(dp / 2) * Math.Sin(dp / 2)) + (Math.Cos(p1) * Math.Cos(p2) * Math.Sin(dl / 2) * Math.Sin(dl / 2));
        return 2 * EarthRadiusM * Math.Asin(Math.Sqrt(h));
    }
}
