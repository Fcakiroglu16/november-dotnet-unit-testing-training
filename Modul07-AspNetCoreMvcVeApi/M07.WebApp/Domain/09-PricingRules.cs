namespace M07.WebApp.Domain;

public static class PricingRules
{
    public const decimal MaxPrice = 1_000_000m;

    /// <summary>Fiyat artışının tek seferde geçemeyeceği oran.</summary>
    public const decimal MaxIncreaseRate = 0.50m;

    public static bool CanChangePrice(decimal currentPrice, decimal newPrice, out string? reason)
    {
        if (newPrice <= 0)
        {
            reason = "Fiyat pozitif olmalıdır.";
            return false;
        }

        if (newPrice > MaxPrice)
        {
            reason = $"Fiyat {MaxPrice:0} üzerinde olamaz.";
            return false;
        }

        if (currentPrice > 0 && newPrice > currentPrice * (1 + MaxIncreaseRate))
        {
            reason = "Tek seferde %50'den fazla zam yapılamaz.";
            return false;
        }

        reason = null;
        return true;
    }
}
