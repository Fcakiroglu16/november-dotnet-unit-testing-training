namespace M05.TestableDesign;

public sealed class TestablePriceService(TimeProvider timeProvider)
{
    public const int NightStartHour = 22;

    public const int NightEndHour = 6;

    public decimal CalculateNightDiscountPrice(decimal basePrice)
    {
        var hour = timeProvider.GetUtcNow().Hour;
        var isNight = hour >= NightStartHour || hour < NightEndHour;

        return isNight ? basePrice * 0.8m : basePrice;
    }
}
