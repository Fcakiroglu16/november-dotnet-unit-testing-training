namespace M01.Foundations.Domain;

/// <summary>Sepet satırı; birim fiyat KDV hariçtir.</summary>
public sealed record CartLine(string ProductCode, decimal UnitPrice, int Quantity)
{
    public decimal LineTotal => UnitPrice * Quantity;
}
