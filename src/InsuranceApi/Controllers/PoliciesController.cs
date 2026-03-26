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
public class PoliciesController(IPolicyRepository repo, IAuditRepository audit) : ControllerBase
{
    /// <summary>Retrieve a paginated list of all policies.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Policy>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100)
            return BadRequest(new ProblemDetails { Title = "Invalid pagination parameters.", Status = 400 });

        var result = await repo.GetAllAsync(page, pageSize, ct);
        return Ok(result);
    }

    /// <summary>Retrieve a single policy by ID.</summary>
    [HttpGet("{policyId:guid}")]
    [ProducesResponseType(typeof(Policy), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid policyId, CancellationToken ct)
    {
        var policy = await repo.GetByIdAsync(policyId, ct);
        return policy is null ? NotFound() : Ok(policy);
    }

    /// <summary>Create a new insurance policy.</summary>
    [HttpPost]
    [Authorize(Policy = InsurancePolicies.Underwriter)]
    [ProducesResponseType(typeof(Policy), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreatePolicyRequest request, CancellationToken ct)
    {
        var policy = new Policy
        {
            PolicyType = request.PolicyType,
            HolderId = request.HolderId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            PremiumAmount = request.PremiumAmount
        };

        var created = await repo.CreateAsync(policy, ct);
        await audit.LogAsync(new AuditLog { EntityType = "Policy", EntityId = created.PolicyId, Action = "Created", PerformedBy = User.Identity?.Name ?? "unknown" }, ct);
        return CreatedAtAction(nameof(GetById), new { policyId = created.PolicyId }, created);
    }

    /// <summary>Delete a policy by ID.</summary>
    [HttpDelete("{policyId:guid}")]
    [Authorize(Policy = InsurancePolicies.AdminOnly)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid policyId, CancellationToken ct)
    {
        var deleted = await repo.DeleteAsync(policyId, ct);
        if (!deleted) return NotFound();
        await audit.LogAsync(new AuditLog { EntityType = "Policy", EntityId = policyId, Action = "Deleted", PerformedBy = User.Identity?.Name ?? "unknown" }, ct);
        return NoContent();
    }
}
