using System.ComponentModel.DataAnnotations;

namespace PatientAdmissionService.DTOs;

public sealed class CreateBedRequest
{
    [Required] public Guid WardId { get; init; }
    [Required, MaxLength(30)] public string BedNumber { get; init; } = string.Empty;
    [RegularExpression("^(Available|Maintenance|Occupied)$")] public string Status { get; init; } = "Available";
}

public sealed class UpdateBedRequest
{
    [Required] public Guid WardId { get; init; }
    [Required, MaxLength(30)] public string BedNumber { get; init; } = string.Empty;
    [RegularExpression("^(Available|Maintenance|Occupied)$")] public string Status { get; init; } = "Available";
}

public sealed class AssignBedRequest
{
    [Required] public Guid PatientId { get; init; }
}

public sealed class BedResponse
{
    public Guid Id { get; init; }
    public Guid WardId { get; init; }
    public string BedNumber { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public Guid? PatientId { get; init; }
    public DateTime? AssignedAt { get; init; }
}
