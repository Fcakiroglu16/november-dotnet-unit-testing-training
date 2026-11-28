using M10.ContainerApi.Domain;
using RabbitMQ.Client;

namespace M10.ContainerApi.Messaging;

/// <summary>Topic exchange'e önceliği taşıyan routing key ile yazar; kanal publisher confirm açık oluşturulmalıdır.</summary>
public sealed class RabbitMqTicketEventPublisher(IChannel channel, string exchange) : ITicketEventPublisher
{
    public const string RoutingKeyPrefix = "ticket.created.";

    public static string RoutingKeyFor(TicketPriority priority) =>
        RoutingKeyPrefix + priority.ToString().ToLowerInvariant();

    public async Task PublishAsync(TicketCreated @event, CancellationToken cancellationToken = default)
    {
        var properties = new BasicProperties
        {
            ContentType = "application/json",
            DeliveryMode = DeliveryModes.Persistent,
            // Tüketici tarafında idempotency için.
            MessageId = @event.Reference,
            Type = TicketCreated.EventType,
        };

        await channel.BasicPublishAsync(
            exchange,
            RoutingKeyFor(@event.Priority),
            mandatory: false,
            basicProperties: properties,
            body: TicketEventSerializer.Serialize(@event),
            cancellationToken: cancellationToken);
    }
}
