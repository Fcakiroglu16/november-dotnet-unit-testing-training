using M01.Foundations.Ports;

namespace M01.Foundations.Infrastructure;

public sealed class InMemoryExchangeRateProvider(IReadOnlyDictionary<string, decimal> rates)
    : IExchangeRateProvider
{
    private readonly IReadOnlyDictionary<string, decimal> _rates = rates;

    public Task<decimal> GetTryRateAsync(string currency, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return _rates.TryGetValue(currency, out var rate)
            ? Task.FromResult(rate)
            : throw new KeyNotFoundException($"'{currency}' için kur tanımlı değil.");
    }
}
