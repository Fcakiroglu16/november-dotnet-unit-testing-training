namespace M01.Foundations.Domain;

public static class DiscountPolicy
{
    public const decimal Threshold = 1_000m;

    public const decimal Rate = 0.10m;

    /// <summary>1000 TL ve üzeri sepetlerde %10 indirim uygular; altında indirim yok.</summary>
    public static decimal CalculateDiscount(decimal subtotal)
    {
        if (subtotal < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(subtotal), subtotal, "Sepet tutarı negatif olamaz.");
        }

        return subtotal >= Threshold
            ? decimal.Round(subtotal * Rate, 2, MidpointRounding.AwayFromZero)
            : 0m;
    }
}
