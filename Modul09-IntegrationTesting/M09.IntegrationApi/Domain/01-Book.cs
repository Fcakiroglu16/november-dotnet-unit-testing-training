using System.ComponentModel.DataAnnotations;

namespace M09.IntegrationApi.Domain;

public sealed class Book
{
    public int Id { get; set; }

    /// <summary>ISBN benzersizdir; kısıt veritabanında uygulanır.</summary>
    [MaxLength(20)]
    public string Isbn { get; set; } = string.Empty;

    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Author { get; set; } = string.Empty;

    public decimal PriceTry { get; set; }

    public int PublishedYear { get; set; }
}
