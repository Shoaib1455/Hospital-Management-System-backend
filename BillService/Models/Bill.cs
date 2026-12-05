namespace BillService.Models
{
    public class Bill
    {
        public Guid Id { get; set; }
        public Guid AppointmentId { get; set; }
        public Guid Patientid { get; set; }
        public Guid Doctorid { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public List<BillCharge> Charges { get; set; } = [];
    }

    public class BillCharge
    {
        public Guid Id { get; set; }
        public Guid BillId { get; set; }
        public Bill? Bill { get; set; }
        public string SourceId { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
