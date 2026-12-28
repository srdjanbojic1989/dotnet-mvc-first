using System.ComponentModel.DataAnnotations;

namespace DotnetMvcFirst.Models;

public class Product
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 999999)]
    public decimal Price { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
