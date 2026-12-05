using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatientAdmissionService.Data;
using PatientAdmissionService.DTOs;
using PatientAdmissionService.Models;

namespace PatientAdmissionService.Controllers;

[ApiController]
[Route("api/wards")]
public sealed class WardsController(AdmissionDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<WardResponse>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await db.Wards.AsNoTracking().OrderBy(x => x.Name)
            .Select(x => new WardResponse { Id = x.Id, Name = x.Name, Code = x.Code, Type = x.Type,
                Capacity = x.Capacity, Description = x.Description, BedCount = x.Beds.Count })
            .ToListAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<WardResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var ward = await db.Wards.AsNoTracking().Where(x => x.Id == id)
            .Select(x => new WardResponse { Id = x.Id, Name = x.Name, Code = x.Code, Type = x.Type,
                Capacity = x.Capacity, Description = x.Description, BedCount = x.Beds.Count })
            .SingleOrDefaultAsync(cancellationToken);
        return ward is null ? NotFound() : Ok(ward);
    }

    [HttpPost]
    public async Task<ActionResult<WardResponse>> Create(CreateWardRequest request, CancellationToken cancellationToken)
    {
        var ward = new Ward { Name = request.Name.Trim(), Code = request.Code.Trim(), Type = request.Type?.Trim(),
            Capacity = request.Capacity, Description = request.Description?.Trim() };
        db.Wards.Add(ward);
        try { await db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException) { return Conflict("A ward with this code already exists."); }
        var response = ToResponse(ward, 0);
        return CreatedAtAction(nameof(GetById), new { id = ward.Id }, response);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateWardRequest request, CancellationToken cancellationToken)
    {
        var ward = await db.Wards.Include(x => x.Beds).SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (ward is null) return NotFound();
        if (request.Capacity < ward.Beds.Count) return Conflict("Capacity cannot be lower than the current number of beds.");
        ward.Name = request.Name.Trim(); ward.Code = request.Code.Trim(); ward.Type = request.Type?.Trim();
        ward.Capacity = request.Capacity; ward.Description = request.Description?.Trim();
        try { await db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException) { return Conflict("A ward with this code already exists."); }
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var ward = await db.Wards.Include(x => x.Beds).SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (ward is null) return NotFound();
        if (ward.Beds.Count != 0) return Conflict("Remove all beds from this ward before deleting it.");
        db.Wards.Remove(ward);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private static WardResponse ToResponse(Ward ward, int bedCount) => new()
    { Id = ward.Id, Name = ward.Name, Code = ward.Code, Type = ward.Type, Capacity = ward.Capacity,
      Description = ward.Description, BedCount = bedCount };
}
