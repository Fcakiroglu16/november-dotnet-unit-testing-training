namespace M02.XUnitBasics;

public sealed class Product(string productCode, string name, decimal price, int stock)
{
    public string ProductCode { get; } = productCode;
    public string Name { get; } = name;
    public decimal Price { get; private set; } = price;
    public int Stock { get; private set; } = stock;

    public void Reserve(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Adet pozitif olmalıdır.");
        }

        if (quantity > Stock)
        {
            throw new InvalidOperationException(
                $"Yetersiz stok. İstenen: {quantity}, mevcut: {Stock}.");
        }

        Stock -= quantity;
    }

    public void IncreasePriceByPercent(decimal percent)
    {
        Price = decimal.Round(Price * (1 + percent / 100m), 2, MidpointRounding.AwayFromZero);
    }
}
