namespace M05.TestableDesign.Legacy;

public sealed class HardToTestPriceService
{
    public decimal CalculateNightDiscountPrice(decimal basePrice)
    {
        var hour = DateTime.UtcNow.Hour;

        Console.WriteLine($"Gece indirimi hesaplanıyor: saat {hour}");

        return hour is >= 22 or < 6
            ? basePrice * 0.8m
            : basePrice;
    }
}
