using M08.LayeredDdd.Domain.ValueObjects;

namespace M08.LayeredDdd.Domain.Events;

public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}

public sealed record OrderPlaced(OrderId OrderId, CustomerId CustomerId, Money Total, DateTimeOffset OccurredAt)
    : IDomainEvent;

public sealed record OrderCancelled(OrderId OrderId, string Reason, DateTimeOffset OccurredAt)
    : IDomainEvent;
