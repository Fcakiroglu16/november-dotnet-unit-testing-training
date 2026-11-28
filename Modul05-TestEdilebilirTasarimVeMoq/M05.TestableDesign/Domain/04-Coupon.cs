namespace M05.TestableDesign.Domain;

public sealed record Coupon(string Code, decimal DiscountRate, DateTimeOffset ExpiresAt)
{
    public bool IsValidAt(DateTimeOffset instant) => instant < ExpiresAt;
}
