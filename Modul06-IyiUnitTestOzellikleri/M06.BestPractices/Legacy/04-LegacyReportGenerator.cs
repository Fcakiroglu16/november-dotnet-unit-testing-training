namespace M06.BestPractices.Legacy;

public sealed class LegacyReportGenerator
{
    private static int _runCount;

    public string Generate(string title, decimal total)
    {
        _runCount++;

        var stamp = DateTime.Now.ToString("yyyyMMdd");

        return $"{stamp}-{_runCount:D4} | {title.ToUpperInvariant()} | {total:0.00}";
    }

    public static void ResetCounterForTests() => _runCount = 0;
}
