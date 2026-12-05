using Microsoft.EntityFrameworkCore;
using BillService.Data;
using BillService.Models;

namespace BillService.Messaging
{
    public class BillStore
    {
        private readonly BillingDbContext _db;
        public BillStore(BillingDbContext db) => _db = db;

        public async Task AddAppointmentAsync(Bill bill, decimal consultationFee)
        {
            if (await _db.Bills.AnyAsync(x => x.AppointmentId == bill.AppointmentId)) return;
            bill.Amount = consultationFee;
            bill.Charges.Add(new BillCharge { Id = Guid.NewGuid(), SourceId = $"consultation:{bill.AppointmentId}", Description = "Consultation", Amount = consultationFee });
            _db.Bills.Add(bill);
            try { await _db.SaveChangesAsync(); } catch (DbUpdateException) { _db.ChangeTracker.Clear(); }
        }

        public async Task<bool> AddLabChargeAsync(Guid appointmentId, Guid testId, string testName, decimal amount)
        {
            if (!await _db.Bills.AnyAsync(x => x.AppointmentId == appointmentId)) return false;
            await _db.Database.ExecuteSqlInterpolatedAsync($"WITH inserted AS (INSERT INTO billing_charges (\"Id\", bill_id, source_id, description, amount, created_at) SELECT gen_random_uuid(), i.\"Id\", {"lab:" + testId}, {testName}, {amount}, now() FROM billing_invoices i WHERE i.appointment_id = {appointmentId} ON CONFLICT (bill_id, source_id) DO NOTHING RETURNING bill_id, amount) UPDATE billing_invoices i SET amount = i.amount + inserted.amount FROM inserted WHERE i.\"Id\" = inserted.bill_id");
            return true;
        }

        public Task<List<Bill>> GetAllAsync() => _db.Bills.Include(x => x.Charges).AsNoTracking().OrderByDescending(x => x.CreatedAt).ToListAsync();
    }
}
