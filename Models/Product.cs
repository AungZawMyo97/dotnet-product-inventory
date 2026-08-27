using System.ComponentModel.DataAnnotations;

namespace ProductInventory.Models;

public sealed class Product
{
    public int Id { get; set; }

    [Required]
    [StringLength(120, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 999999999)]
    public int Price { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
}
