using Asp.Versioning;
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
public class VehiclesController(IVehicleRepository repo, IAuditRepository audit) : ControllerBase
{
    /// <summary>Get a vehicle by ID.</summary>
    [HttpGet("{vehicleId:guid}")]
    [ProducesResponseType(typeof(Vehicle), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid vehicleId, CancellationToken ct)
    {
        var vehicle = await repo.GetByIdAsync(vehicleId, ct);
        return vehicle is null ? NotFound() : Ok(vehicle);
    }

    /// <summary>Get all vehicles on a policy.</summary>
    [HttpGet("policy/{policyId:guid}")]
    [ProducesResponseType(typeof(IEnumerable<Vehicle>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByPolicy(Guid policyId, CancellationToken ct) =>
        Ok(await repo.GetByPolicyIdAsync(policyId, ct));

    /// <summary>Add a vehicle to a policy. Performs VIN lookup stub validation.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Vehicle), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateVehicleRequest request, CancellationToken ct)
    {
        // VIN lookup stub — in production this would call an external DVLA/VIN API
        if (request.Vin.Length != 17)
            return BadRequest(new ProblemDetails { Title = "VIN must be exactly 17 characters.", Status = 400 });

        var vehicle = new Vehicle
        {
            PolicyId = request.PolicyId,
            Make = request.Make,
            Model = request.Model,
            Year = request.Year,
            Vin = request.Vin.ToUpper(),
            RegistrationPlate = request.RegistrationPlate.ToUpper()
        };

        var created = await repo.CreateAsync(vehicle, ct);
        await audit.LogAsync(new AuditLog { EntityType = "Vehicle", EntityId = created.VehicleId, Action = "Added", PerformedBy = User.Identity?.Name ?? "unknown" }, ct);
        return CreatedAtAction(nameof(GetById), new { vehicleId = created.VehicleId }, created);
    }

    /// <summary>Remove a vehicle from a policy.</summary>
    [HttpDelete("{vehicleId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid vehicleId, CancellationToken ct)
    {
        var deleted = await repo.DeleteAsync(vehicleId, ct);
        if (!deleted) return NotFound();
        await audit.LogAsync(new AuditLog { EntityType = "Vehicle", EntityId = vehicleId, Action = "Removed", PerformedBy = User.Identity?.Name ?? "unknown" }, ct);
        return NoContent();
    }
}
