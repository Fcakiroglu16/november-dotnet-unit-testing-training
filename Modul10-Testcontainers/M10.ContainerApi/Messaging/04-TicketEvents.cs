using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using M10.ContainerApi.Domain;

namespace M10.ContainerApi.Messaging;

/// <summary>Broker üzerinden giden olay sözleşmesi; tüketiciler bu şekle güvenir.</summary>
public sealed record TicketCreated(
    string Reference,
    string Subject,
    string CustomerEmail,
    TicketPriority Priority,
    DateTimeOffset CreatedAt)
{
    public const string EventType = nameof(TicketCreated);

    public static TicketCreated From(Ticket ticket) => new(
        ticket.Reference,
        ticket.Subject,
        ticket.CustomerEmail,
        ticket.Priority,
        ticket.CreatedAt);
}

/// <summary>Enum'lar sayı değil metin olarak yazılır; enum sırası değişse de sözleşme bozulmaz.</summary>
public static class TicketEventSerializer
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    public static string SerializeToString(TicketCreated @event) =>
        JsonSerializer.Serialize(@event, Options);

    public static byte[] Serialize(TicketCreated @event) =>
        Encoding.UTF8.GetBytes(SerializeToString(@event));

    public static TicketCreated Deserialize(ReadOnlySpan<byte> body) =>
        JsonSerializer.Deserialize<TicketCreated>(body, Options)
        ?? throw new JsonException("Boş TicketCreated mesajı.");

    public static TicketCreated Deserialize(string json) =>
        Deserialize(Encoding.UTF8.GetBytes(json));
}

public interface ITicketEventPublisher
{
    Task PublishAsync(TicketCreated @event, CancellationToken cancellationToken = default);
}
