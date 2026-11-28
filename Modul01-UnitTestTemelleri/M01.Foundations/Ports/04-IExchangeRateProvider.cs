namespace M01.Foundations.Ports;

public interface IExchangeRateProvider
{
    /// <summary>1 birim <paramref name="currency"/> kaç TL eder?</summary>
    Task<decimal> GetTryRateAsync(string currency, CancellationToken cancellationToken = default);
}
