using M04.TestDoubles.Ports;

namespace M04.TestDoubles;

public sealed class OrderService(
    IInventory inventory,
    IOrderNumberGenerator orderNumberGenerator,
    IEmailSender emailSender,
    IAuditLog auditLog)
{
    public OrderResult Place(string customerEmail, IReadOnlyList<OrderLine> lines)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(customerEmail);
        ArgumentNullException.ThrowIfNull(lines);

        if (lines.Count == 0)
        {
            return OrderResult.Failure("Sipariş en az bir satır içermelidir.");
        }

        foreach (var line in lines)
        {
            if (inventory.AvailableQuantity(line.ProductCode) < line.Quantity)
            {
                auditLog.Write($"Stok yetersiz: {line.ProductCode}");
                return OrderResult.Failure($"'{line.ProductCode}' için yeterli stok yok.");
            }
        }

        foreach (var line in lines)
        {
            inventory.Reserve(line.ProductCode, line.Quantity);
        }

        var orderNumber = orderNumberGenerator.Next();

        emailSender.SendOrderConfirmation(customerEmail, orderNumber);

        auditLog.Write($"Sipariş oluşturuldu: {orderNumber}");

        return OrderResult.Success(orderNumber);
    }

    public static decimal Total(IReadOnlyList<OrderLine> lines) =>
        lines.Sum(l => l.Quantity * l.UnitPrice);
}
