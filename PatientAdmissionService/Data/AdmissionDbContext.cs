using Microsoft.EntityFrameworkCore;
using PatientAdmissionService.Models;

namespace PatientAdmissionService.Data;

public sealed class AdmissionDbContext(DbContextOptions<AdmissionDbContext> options) : DbContext(options)
{
    public DbSet<Ward> Wards => Set<Ward>();
    public DbSet<Bed> Beds => Set<Bed>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ward>(entity =>
        {
            entity.ToTable("ipd_wards");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Code).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Code).HasMaxLength(30).IsRequired();
            entity.HasMany(x => x.Beds).WithOne(x => x.Ward).HasForeignKey(x => x.WardId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Bed>(entity =>
        {
            entity.ToTable("ipd_beds");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.WardId, x.BedNumber }).IsUnique();
            entity.HasIndex(x => x.PatientId).IsUnique().HasFilter("patient_id IS NOT NULL");
            entity.Property(x => x.BedNumber).HasMaxLength(30).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(30).IsRequired();
            entity.Property(x => x.PatientId).HasColumnName("patient_id");
            entity.Property(x => x.WardId).HasColumnName("ward_id");
            entity.Property(x => x.BedNumber).HasColumnName("bed_number");
            entity.Property(x => x.AssignedAt).HasColumnName("assigned_at");
        });
    }
}
