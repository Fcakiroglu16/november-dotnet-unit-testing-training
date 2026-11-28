namespace M06.BestPractices;

public sealed class ShoppingBasket
{
    private readonly List<(string ProductCode, int Quantity)> _items = [];

    public void Add(string productCode, int quantity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(productCode);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        var index = _items.FindIndex(x => x.ProductCode == productCode);
        if (index >= 0)
        {
            _items[index] = (productCode, _items[index].Quantity + quantity);
            return;
        }

        _items.Add((productCode, quantity));
    }

    public int TotalQuantity => _items.Sum(x => x.Quantity);

    public int QuantityOf(string productCode) =>
        _items.Where(x => x.ProductCode == productCode).Sum(x => x.Quantity);

    public int DistinctItemCount => _items.Count;
}
