using System.Text;
using Confluent.Kafka;

namespace M10.ContainerApi.Messaging;

/// <summary>Anahtar müşteri e-postasıdır; aynı müşterinin mesajları aynı partition'a düşer ve sırası korunur.</summary>
public sealed class KafkaTicketEventPublisher(IProducer<string, string> producer, string topic) : ITicketEventPublisher
{
    public const string EventTypeHeader = "event-type";

    public async Task PublishAsync(TicketCreated @event, CancellationToken cancellationToken = default)
    {
        var message = new Message<string, string>
        {
            Key = @event.CustomerEmail,
            Value = TicketEventSerializer.SerializeToString(@event),
            Headers = new Headers { { EventTypeHeader, Encoding.UTF8.GetBytes(TicketCreated.EventType) } },
        };

        await producer.ProduceAsync(topic, message, cancellationToken);
    }
}
