using M08.LayeredDdd.Domain.Events;
using M08.LayeredDdd.Domain.ValueObjects;

namespace M08.LayeredDdd.Domain.Entities;

public enum OrderStatus { Draft = 0, Placed = 1, Cancelled = 2 }

public sealed record OrderLine(string ProductCode, int Quantity, Money UnitPrice)
{
    public Money LineTotal => UnitPrice.Multiply(Quantity);
}

public sealed class Order
{
    public static readonly Money MaxTotal = Money.Try(500_000m);

    private readonly List<OrderLine> _lines = [];
    private readonly List<IDomainEvent> _events = [];

    public Order(OrderId id, CustomerId customerId)
    {
        Id = id;
        CustomerId = customerId;
        Status = OrderStatus.Draft;
    }

    public OrderId Id { get; }

    public CustomerId CustomerId { get; }

    public OrderStatus Status { get; private set; }

    public IReadOnlyList<OrderLine> Lines => _lines;

    /// <summary>Henüz yayınlanmamış alan olayları.</summary>
    public IReadOnlyList<IDomainEvent> DomainEvents => _events;

    public Money Total =>
        _lines.Count == 0
            ? Money.Try(0m)
            : _lines.Select(l => l.LineTotal).Aggregate((a, b) => a.Add(b));

    public void AddLine(string productCode, int quantity, Money unitPrice)
    {
        if (Status != OrderStatus.Draft)
        {
            throw new InvalidOperationException(
                $"Yalnızca taslak siparişe satır eklenebilir. Mevcut durum: {Status}.");
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(productCode);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        var candidate = new OrderLine(productCode, quantity, unitPrice);

        var projectedTotal = Total.Add(candidate.LineTotal);
        if (projectedTotal.Amount > MaxTotal.Amount)
        {
            throw new InvalidOperationException(
                $"Sipariş toplamı {MaxTotal} limitini aşamaz. Denenen: {projectedTotal}.");
        }

        _lines.Add(candidate);
    }

    public void Place(DateTimeOffset now)
    {
        if (Status != OrderStatus.Draft)
        {
            throw new InvalidOperationException($"Sipariş zaten {Status} durumunda.");
        }

        if (_lines.Count == 0)
        {
            throw new InvalidOperationException("Boş sipariş verilemez.");
        }

        Status = OrderStatus.Placed;

        _events.Add(new OrderPlaced(Id, CustomerId, Total, now));
    }

    public void Cancel(string reason, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);

        if (Status != OrderStatus.Placed)
        {
            throw new InvalidOperationException(
                $"Yalnızca verilmiş sipariş iptal edilebilir. Mevcut durum: {Status}.");
        }

        Status = OrderStatus.Cancelled;
        _events.Add(new OrderCancelled(Id, reason, now));
    }

    /// <summary>Olaylar yayınlandıktan sonra kuyruğu temizler.</summary>
    public IReadOnlyList<IDomainEvent> DequeueEvents()
    {
        var snapshot = _events.ToList();
        _events.Clear();
        return snapshot;
    }

    public override bool Equals(object? obj) => obj is Order other && Id.Equals(other.Id);

    public override int GetHashCode() => Id.GetHashCode();
}
