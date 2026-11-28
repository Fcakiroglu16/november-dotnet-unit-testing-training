using M01.Foundations.Domain;

namespace M01.Foundations.Ports;

/// <summary>Sepeti yabancı para biriminde fiyatlandırır.</summary>
public sealed class PricingService(IExchangeRateProvider rateProvider)
{
    private readonly IExchangeRateProvider _rateProvider =
        rateProvider ?? throw new ArgumentNullException(nameof(rateProvider));

    public async Task<decimal> TotalInAsync(
        Cart cart,
        string currency,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(cart);
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);

        var rate = await _rateProvider.GetTryRateAsync(currency, cancellationToken);

        if (rate <= 0)
        {
            throw new InvalidOperationException($"'{currency}' için geçersiz kur: {rate}");
        }

        // İki ondalığa yuvarlar; varsayılan MidpointRounding.ToEven (banker's rounding).
        return decimal.Round(cart.Total() / rate, 2);
    }
}
