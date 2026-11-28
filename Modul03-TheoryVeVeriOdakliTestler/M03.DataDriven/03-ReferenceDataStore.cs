using System.Diagnostics;

namespace M03.DataDriven;

public sealed class ReferenceDataStore : IDisposable
{
    public static int InstanceCount;

    private readonly Dictionary<string, string> _cityCodes;

    public ReferenceDataStore()
    {
        Interlocked.Increment(ref InstanceCount);

        var stopwatch = Stopwatch.StartNew();
        _cityCodes = new Dictionary<string, string>
        {
            ["34"] = "İstanbul",
            ["06"] = "Ankara",
            ["35"] = "İzmir",
            ["16"] = "Bursa",
        };
        Thread.Sleep(50);
        LoadDuration = stopwatch.Elapsed;
    }

    public TimeSpan LoadDuration { get; }

    public bool IsDisposed { get; private set; }

    public string? CityFor(string plateCode) => _cityCodes.GetValueOrDefault(plateCode);

    public void Dispose() => IsDisposed = true;
}
