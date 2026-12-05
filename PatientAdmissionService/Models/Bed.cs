using System.ComponentModel.DataAnnotations;

namespace PatientAdmissionService.Models;

public sealed class Bed
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid WardId { get; set; }
    public Ward? Ward { get; set; }

    [Required, MaxLength(30)]
    public string BedNumber { get; set; } = string.Empty;

    [MaxLength(30)]
    public string Status { get; set; } = "Available";

    // Patient identity is owned by PatientService; this service stores only its identifier.
    public Guid? PatientId { get; set; }
    public DateTime? AssignedAt { get; set; }
}
