using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatientAdmissionService.Data;
using PatientAdmissionService.DTOs;
using PatientAdmissionService.Models;

namespace PatientAdmissionService.Controllers;

[ApiController]
[Route("api/beds")]
public sealed class BedsController(AdmissionDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BedResponse>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await db.Beds.AsNoTracking().OrderBy(x => x.WardId).ThenBy(x => x.BedNumber)
            .Select(x => new BedResponse { Id = x.Id, WardId = x.WardId, BedNumber = x.BedNumber,
                Status = x.Status, PatientId = x.PatientId, AssignedAt = x.AssignedAt })
            .ToListAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BedResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var bed = await db.Beds.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        return bed is null ? NotFound() : Ok(ToResponse(bed));
    }

    [HttpPost]
    public async Task<ActionResult<BedResponse>> Create(CreateBedRequest request, CancellationToken cancellationToken)
    {
        var ward = await db.Wards.SingleOrDefaultAsync(x => x.Id == request.WardId, cancellationToken);
        if (ward is null) return BadRequest("The specified ward does not exist.");
        if (await db.Beds.CountAsync(x => x.WardId == request.WardId, cancellationToken) >= ward.Capacity)
            return Conflict("The ward has reached its bed capacity.");
        var bed = new Bed { WardId = request.WardId, BedNumber = request.BedNumber.Trim(), Status = request.Status };
        db.Beds.Add(bed);
        try { await db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException) { return Conflict("That bed number already exists in this ward."); }
        return CreatedAtAction(nameof(GetById), new { id = bed.Id }, ToResponse(bed));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateBedRequest request, CancellationToken cancellationToken)
    {
        var bed = await db.Beds.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (bed is null) return NotFound();
        var ward = await db.Wards.SingleOrDefaultAsync(x => x.Id == request.WardId, cancellationToken);
        if (ward is null) return BadRequest("The specified ward does not exist.");
        if (bed.WardId != request.WardId && await db.Beds.CountAsync(x => x.WardId == request.WardId, cancellationToken) >= ward.Capacity)
            return Conflict("The ward has reached its bed capacity.");
        if (bed.PatientId is not null && request.Status != "Occupied")
            return Conflict("Release the assigned patient before changing this bed's status.");
        if (bed.PatientId is null && request.Status == "Occupied")
            return BadRequest("Use the assign endpoint to occupy a bed.");
        bed.WardId = request.WardId;
        bed.BedNumber = request.BedNumber.Trim();
        if (bed.PatientId is null) bed.Status = request.Status;
        try { await db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException) { return Conflict("That bed number already exists in this ward."); }
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var bed = await db.Beds.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (bed is null) return NotFound();
        if (bed.PatientId is not null) return Conflict("Release the assigned patient before removing this bed.");
        db.Beds.Remove(bed);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/assign")]
    public async Task<ActionResult<BedResponse>> Assign(Guid id, AssignBedRequest request, CancellationToken cancellationToken)
    {
        if (request.PatientId == Guid.Empty) return BadRequest("A valid patientId is required.");
        var bed = await db.Beds.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (bed is null) return NotFound();
        if (bed.Status != "Available" || bed.PatientId is not null)
            return Conflict("Only an available bed can be assigned.");
        // A patient is part of at most one active IPD bed assignment.
        if (await db.Beds.AnyAsync(x => x.PatientId == request.PatientId, cancellationToken))
            return Conflict("This patient already has an assigned IPD bed.");
        bed.PatientId = request.PatientId;
        bed.Status = "Occupied";
        bed.AssignedAt = DateTime.UtcNow;
        try { await db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException) { return Conflict("The bed assignment conflicts with a concurrent change."); }
        return Ok(ToResponse(bed));
    }

    [HttpPost("{id:guid}/release")]
    public async Task<ActionResult<BedResponse>> Release(Guid id, CancellationToken cancellationToken)
    {
        var bed = await db.Beds.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (bed is null) return NotFound();
        if (bed.PatientId is null) return Conflict("This bed has no assigned patient.");
        bed.PatientId = null;
        bed.AssignedAt = null;
        bed.Status = "Available";
        await db.SaveChangesAsync(cancellationToken);
        return Ok(ToResponse(bed));
    }

    private static BedResponse ToResponse(Bed bed) => new()
    { Id = bed.Id, WardId = bed.WardId, BedNumber = bed.BedNumber, Status = bed.Status,
      PatientId = bed.PatientId, AssignedAt = bed.AssignedAt };
}
