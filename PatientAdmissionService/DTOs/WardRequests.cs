using System.ComponentModel.DataAnnotations;

namespace PatientAdmissionService.DTOs;

public class CreateWardRequest
{
    [Required, MaxLength(100)] public string Name { get; init; } = string.Empty;
    [Required, MaxLength(30)] public string Code { get; init; } = string.Empty;
    [MaxLength(100)] public string? Type { get; init; }
    [Range(1, 10000)] public int Capacity { get; init; }
    [MaxLength(500)] public string? Description { get; init; }
}

public sealed class UpdateWardRequest : CreateWardRequest { }

public sealed class WardResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Code { get; init; } = string.Empty;
    public string? Type { get; init; }
    public int Capacity { get; init; }
    public string? Description { get; init; }
    public int BedCount { get; init; }
}
