using BillService.Messaging;
using Microsoft.AspNetCore.Mvc;

namespace BillService.Controllers
{
    [ApiController]
    [Route("api/bills")]
    public class BillController : ControllerBase
    {
        private readonly BillStore _store;

        public BillController(BillStore store)
        {
            _store = store;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok((await _store.GetAllAsync()).Select(bill => new
        {
            bill.Id,
            bill.AppointmentId,
            bill.Patientid,
            bill.Doctorid,
            bill.Amount,
            bill.Status,
            bill.CreatedAt,
            Charges = bill.Charges.Select(charge => new
            { charge.Id, charge.SourceId, charge.Description, charge.Amount, charge.CreatedAt })
        }));
    }
}
