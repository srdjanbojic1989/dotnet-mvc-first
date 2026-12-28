using System.ComponentModel.DataAnnotations;

namespace DotnetMvcFirst.Models;

public class Admin
{
    public int Id { get; set; }

    [Required]
    [StringLength(64)]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
