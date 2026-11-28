namespace M04.TestDoubles;

public sealed record OrderLine(string ProductCode, int Quantity, decimal UnitPrice);

public sealed record OrderResult(bool IsSuccessful, string? OrderNumber, string? FailureReason)
{
    public static OrderResult Success(string orderNumber) => new(true, orderNumber, null);
    public static OrderResult Failure(string reason) => new(false, null, reason);
}
