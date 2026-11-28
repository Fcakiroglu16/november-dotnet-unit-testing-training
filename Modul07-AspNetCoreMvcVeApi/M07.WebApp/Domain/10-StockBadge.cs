namespace M07.WebApp.Domain;

public static class StockBadge
{
    public const int UrgencyThreshold = 5;

    public static string For(int stock) => stock switch
    {
        < 0 => throw new ArgumentOutOfRangeException(nameof(stock), "Stok negatif olamaz."),
        0 => "Tükendi",
        < UrgencyThreshold => $"Son {stock} ürün",
        _ => "Stokta",
    };
}
