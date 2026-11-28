using M08.LayeredDdd.Application.Ports;
using M08.LayeredDdd.Domain.Entities;
using M08.LayeredDdd.Application.Cqrs;
using M08.LayeredDdd.Domain.ValueObjects;

namespace M08.LayeredDdd.Application.UseCases;

public sealed record PlaceOrderCommand(OrderId OrderId, CustomerId CustomerId, IReadOnlyList<PlaceOrderLine> Lines)
    : ICommand<PlaceOrderResult>;

public sealed record PlaceOrderLine(string ProductCode, int Quantity, decimal UnitPrice);

public sealed record PlaceOrderResult(bool IsSuccessful, OrderId? OrderId, decimal Total, string? Error)
{
    public static PlaceOrderResult Success(OrderId id, decimal total) => new(true, id, total, null);

    public static PlaceOrderResult Failure(string error) => new(false, null, 0m, error);
}

public sealed class PlaceOrderHandler(
    IOrderRepository orderRepository,
    ICustomerDirectory customerDirectory,
    IDomainEventPublisher eventPublisher,
    TimeProvider timeProvider) : ICommandHandler<PlaceOrderCommand, PlaceOrderResult>
{
    public static readonly decimal LoyalCustomerLimit = 500_000m;

    public static readonly decimal StandardCustomerLimit = 50_000m;

    public async Task<PlaceOrderResult> HandleAsync(
        PlaceOrderCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (command.Lines.Count == 0)
        {
            return PlaceOrderResult.Failure("Sipariş en az bir satır içermelidir.");
        }

        var isLoyal = await customerDirectory.IsLoyalAsync(command.CustomerId, cancellationToken);
        var limit = isLoyal ? LoyalCustomerLimit : StandardCustomerLimit;

        var order = new Order(command.OrderId, command.CustomerId);

        try
        {
            foreach (var line in command.Lines)
            {
                order.AddLine(line.ProductCode, line.Quantity, new Money(line.UnitPrice, "TRY"));
            }

            if (order.Total.Amount > limit)
            {
                return PlaceOrderResult.Failure(
                    $"Sipariş tutarı {limit:0} TL limitini aşıyor.");
            }

            order.Place(timeProvider.GetUtcNow());
        }
        catch (InvalidOperationException exception)
        {
            return PlaceOrderResult.Failure(exception.Message);
        }

        await orderRepository.SaveAsync(order, cancellationToken);

        await eventPublisher.PublishAsync(order.DequeueEvents(), cancellationToken);

        return PlaceOrderResult.Success(order.Id, order.Total.Amount);
    }
}
