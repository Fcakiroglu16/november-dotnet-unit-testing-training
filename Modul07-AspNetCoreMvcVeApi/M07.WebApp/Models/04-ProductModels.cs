using System.ComponentModel.DataAnnotations;

namespace M07.WebApp.Models;

public sealed record ProductViewModel(int Id, string Name, decimal Price, int Stock);

public sealed class CreateProductRequest
{
    [Required]
    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int Stock { get; set; }

    public string? NotificationEmail { get; set; }
}

public sealed class UpdateProductRequest
{
    [Required]
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
}
