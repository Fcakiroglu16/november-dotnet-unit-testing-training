using System.Globalization;

namespace M06.BestPractices.Flaky;

public sealed class CampaignWindow(DateTimeOffset startsAt, DateTimeOffset endsAt, TimeProvider time)
{
    public bool IsOpen
    {
        get
        {
            var now = time.GetUtcNow();
            return now >= startsAt && now < endsAt;
        }
    }
}

public static class PriceLabel
{
    public static string Format(decimal amount, CultureInfo culture) => amount.ToString("N2", culture);
}

public sealed class CouponCodeGenerator(Random random)
{
    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; // O/0, I/1 bilinçli olarak yok

    public string Next(int length = 8)
    {
        var chars = new char[length];
        for (var i = 0; i < chars.Length; i++)
        {
            chars[i] = Alphabet[random.Next(Alphabet.Length)];
        }

        return new string(chars);
    }
}

public sealed class ReportExportJob(TimeProvider time, TimeSpan processingTime)
{
    private readonly TaskCompletionSource _completion = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public bool IsCompleted => _completion.Task.IsCompleted;

    public Task Completion => _completion.Task;

    public void Start() => _ = RunAsync();

    private async Task RunAsync()
    {
        await Task.Delay(processingTime, time);
        _completion.TrySetResult();
    }
}
