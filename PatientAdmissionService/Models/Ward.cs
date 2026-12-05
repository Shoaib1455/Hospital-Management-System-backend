using System.ComponentModel.DataAnnotations;

namespace PatientAdmissionService.Models;

public sealed class Ward
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string Code { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Type { get; set; }

    [Range(1, 10000)]
    public int Capacity { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Bed> Beds { get; set; } = new List<Bed>();
}
