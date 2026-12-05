using Microsoft.AspNetCore.Mvc;

namespace LabService.Controllers;

[ApiController]
[Route("api/lab/catalog")]
public sealed class LabTestCatalogController : ControllerBase
{
    private static readonly object[] Tests =
    [
        new { Code = "CBC", Name = "Complete Blood Count", Price = 1800m, Currency = "PKR" },
        new { Code = "CMP", Name = "Comprehensive Metabolic Panel", Price = 3200m, Currency = "PKR" },
        new { Code = "XRAY-CHEST", Name = "Chest X-Ray", Price = 2500m, Currency = "PKR" },
        new { Code = "LFT", Name = "Liver Function Tests", Price = 2200m, Currency = "PKR" }
    ];

    [HttpGet]
    public IActionResult GetAll() => Ok(Tests);
}
