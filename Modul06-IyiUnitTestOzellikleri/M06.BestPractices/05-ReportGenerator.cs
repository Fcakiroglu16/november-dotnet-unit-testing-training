using System.Globalization;

namespace M06.BestPractices;

public interface IReportSequence
{
    int Next();
}

public sealed class InMemoryReportSequence : IReportSequence
{
    private int _current;
    public int Next() => Interlocked.Increment(ref _current);
}

public sealed class ReportGenerator(TimeProvider timeProvider, IReportSequence sequence)
{
    // Büyük harf dönüşümü (ı/i) ve ondalık ayıracı kültüre bağlı olduğu için kültür sabitlenir.
    private static readonly CultureInfo ReportCulture = CultureInfo.GetCultureInfo("tr-TR");

    public string Generate(string title, decimal total)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        var stamp = timeProvider.GetLocalNow().ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        var number = sequence.Next();

        return string.Create(
            ReportCulture,
            $"{stamp}-{number:D4} | {title.ToUpper(ReportCulture)} | {total:0.00}");
    }
}
