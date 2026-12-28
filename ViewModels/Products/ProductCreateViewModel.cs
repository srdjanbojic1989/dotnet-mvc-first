using System.ComponentModel.DataAnnotations;

namespace DotnetMvcFirst.ViewModels.Products;

public class ProductCreateViewModel
{
    [Required]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 999999)]
    public decimal Price { get; set; }
}
