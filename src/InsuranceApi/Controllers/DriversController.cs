using Asp.Versioning;
using InsuranceApi.Attributes;
using InsuranceApi.Authorization;
using InsuranceApi.Core.Interfaces;
using InsuranceApi.Core.Models;
using InsuranceApi.Core.Models.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InsuranceApi.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(Policy = InsurancePolicies.PolicyHolder)]
public class DriversController(IDriverRepository repo, IAuditRepository audit) : ControllerBase
{
    /// <summary>Get a driver profile by ID.</summary>
    [HttpGet("{driverId:guid}")]
    [ProducesResponseType(typeof(Driver), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid driverId, CancellationToken ct)
    {
        var driver = await repo.GetByIdAsync(driverId, ct);
        return driver is null ? NotFound() : Ok(driver);
    }

    /// <summary>Register a new driver.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Driver), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateDriverRequest request, CancellationToken ct)
    {
        if (await repo.LicenceExistsAsync(request.LicenceNumber, ct))
            return Conflict(new ProblemDetails { Title = "A driver with this licence number already exists.", Status = 409 });

        var driver = new Driver
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            LicenceNumber = request.LicenceNumber,
            DateOfBirth = request.DateOfBirth,
            RiskScore = CalculateInitialRiskScore(request.DateOfBirth),
            LinkedPolicyIds = request.LinkedPolicyId.HasValue ? [request.LinkedPolicyId.Value] : []
        };

        var created = await repo.CreateAsync(driver, ct);
        await audit.LogAsync(new AuditLog { EntityType = "Driver", EntityId = created.DriverId, Action = "Registered", PerformedBy = User.Identity?.Name ?? "unknown" }, ct);
        return CreatedAtAction(nameof(GetById), new { driverId = created.DriverId }, created);
    }

    /// <summary>
    /// [DEPRECATED] Get a driver's risk assessment. Use /premiums endpoint instead.
    /// </summary>
    [HttpGet("{driverId:guid}/risk")]
    [Deprecated("1.0", "Use the /api/v1/premiums endpoint for risk-based calculations.", "/api/v1/premiums", 2026, 6, 30)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetRiskAssessment(Guid driverId, CancellationToken ct)
    {
        var driver = await repo.GetByIdAsync(driverId, ct);
        if (driver is null) return NotFound();
        return Ok(new { driverId = driver.DriverId, riskScore = driver.RiskScore, riskBand = driver.RiskScore < 30 ? "Low" : driver.RiskScore < 70 ? "Medium" : "High" });
    }

    private static int CalculateInitialRiskScore(DateOnly dateOfBirth)
    {
        var age = DateTime.UtcNow.Year - dateOfBirth.Year;
        return age switch
        {
            < 25 => 80,
            < 35 => 30,
            < 65 => 20,
            _ => 50
        };
    }
}
