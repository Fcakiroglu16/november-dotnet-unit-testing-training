namespace M03.DataDriven;

public enum ShippingZone
{
    /// <summary>Şehir içi.</summary>
    Local = 0,
    /// <summary>Yurt içi.</summary>
    Domestic = 1,
    /// <summary>Yurt dışı.</summary>
    International = 2,
}

public static class ShippingCalculator
{
    private const decimal FreeShippingThreshold = 2_000m;

    private static decimal BaseFee(ShippingZone zone) => zone switch
    {
        ShippingZone.Local => 30m,
        ShippingZone.Domestic => 60m,
        ShippingZone.International => 250m,
        _ => throw new ArgumentOutOfRangeException(nameof(zone), zone, "Bilinmeyen bölge."),
    };

    private static decimal PerKiloFee(ShippingZone zone) => zone switch
    {
        ShippingZone.Local => 2m,
        ShippingZone.Domestic => 5m,
        ShippingZone.International => 20m,
        _ => throw new ArgumentOutOfRangeException(nameof(zone), zone, "Bilinmeyen bölge."),
    };

    /// <summary>2000 TL ve üzeri siparişte şehir içi/yurt içi kargo bedava (yurt dışı hariç); ilk 1 kg taban ücrete dahil, sonraki her kg ek ücretli.</summary>
    public static decimal Calculate(decimal orderTotal, double weightKg, ShippingZone zone)
    {
        if (orderTotal < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(orderTotal), "Sipariş tutarı negatif olamaz.");
        }

        if (weightKg <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(weightKg), "Ağırlık pozitif olmalıdır.");
        }

        if (orderTotal >= FreeShippingThreshold && zone != ShippingZone.International)
        {
            return 0m;
        }

        // Math.Ceiling: 1.2 kg da 2 kg sayılır (kargo firmaları böyle çalışır).
        var billableExtraKilos = Math.Max(0, (int)Math.Ceiling(weightKg) - 1);

        return BaseFee(zone) + billableExtraKilos * PerKiloFee(zone);
    }
}
