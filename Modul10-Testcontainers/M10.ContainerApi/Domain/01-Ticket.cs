namespace M10.ContainerApi.Domain;

public enum TicketPriority { Low = 0, Normal = 1, High = 2, Critical = 3 }

public sealed class Ticket
{
    public int Id { get; set; }

    /// <summary>İş tarafındaki benzersiz referans (ör. DST-2026-0001).</summary>
    public string Reference { get; set; } = string.Empty;

    public string Subject { get; set; } = string.Empty;

    public string CustomerEmail { get; set; } = string.Empty;

    public TicketPriority Priority { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public List<string> Tags { get; set; } = [];
}
