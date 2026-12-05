using BillService.Models;
using Microsoft.EntityFrameworkCore;

namespace BillService.Data;

public sealed class BillingDbContext(DbContextOptions<BillingDbContext> options) : DbContext(options)
{
    public DbSet<Bill> Bills => Set<Bill>();
    public DbSet<BillCharge> Charges => Set<BillCharge>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bill>(e =>
        {
            e.ToTable("billing_invoices");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.AppointmentId).IsUnique();
            e.Property(x => x.AppointmentId).HasColumnName("appointment_id");
            e.Property(x => x.Patientid).HasColumnName("patient_id");
            e.Property(x => x.Doctorid).HasColumnName("doctor_id");
            e.Property(x => x.Amount).HasColumnName("amount").HasPrecision(12, 2);
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(30);
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.HasMany(x => x.Charges).WithOne(x => x.Bill).HasForeignKey(x => x.BillId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<BillCharge>(e =>
        {
            e.ToTable("billing_charges");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.BillId, x.SourceId }).IsUnique();
            e.Property(x => x.BillId).HasColumnName("bill_id");
            e.Property(x => x.SourceId).HasColumnName("source_id").HasMaxLength(100);
            e.Property(x => x.Description).HasColumnName("description").HasMaxLength(200);
            e.Property(x => x.Amount).HasColumnName("amount").HasPrecision(12, 2);
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
        });
    }
}
