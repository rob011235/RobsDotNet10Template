using System.ComponentModel.DataAnnotations;

namespace MyApp.Infrastructure.Entities;

public class ContactSubmission
{
    [Key]
    public Guid Id { get; set; }               // non-nullable PK

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string Message { get; set; } = string.Empty;
    
    [Required]
    public DateTime CreatedAtUtc { get; set; } // non-nullable, required
}
