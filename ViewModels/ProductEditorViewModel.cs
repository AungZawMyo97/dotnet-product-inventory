using System.ComponentModel.DataAnnotations;

namespace ProductInventory.ViewModels;

public sealed class ProductEditorViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enter a product name.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Product name must be 2 to 120 characters.")]
    [Display(Name = "Product name")]
    public string Name { get; set; } = string.Empty;

    [Range(0, 999999999, ErrorMessage = "Price must be a whole number and cannot be negative.")]
    public int Price { get; set; }
}
