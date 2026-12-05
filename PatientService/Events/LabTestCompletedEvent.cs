namespace PatientService.Events;

public sealed class LabTestCompletedEvent
{
    public Guid AppointmentId { get; set; }
    public Guid TestId { get; set; }
    public string TestName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}
