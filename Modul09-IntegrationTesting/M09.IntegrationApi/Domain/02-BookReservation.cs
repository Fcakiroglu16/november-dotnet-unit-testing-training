namespace M09.IntegrationApi.Domain;

/// <summary>Süresi dolan ayırmalar arka plan servisi tarafından temizlenir.</summary>
public sealed class BookReservation
{
    public int Id { get; set; }

    public int BookId { get; set; }

    public string CustomerEmail { get; set; } = string.Empty;

    /// <summary>Bu ana gelindiğinde (dahil) ayırma geçersizdir.</summary>
    public DateTimeOffset ExpiresAtUtc { get; set; }
}
