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
public class ClaimsController(IClaimRepository repo, IAuditRepository audit) : ControllerBase
{
    /// <summary>Retrieve a claim by ID.</summary>
    [HttpGet("{claimId:guid}")]
    [ProducesResponseType(typeof(Claim), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid claimId, CancellationToken ct)
    {
        var claim = await repo.GetByIdAsync(claimId, ct);
        return claim is null ? NotFound() : Ok(claim);
    }

    /// <summary>Get all claims for a policy.</summary>
    [HttpGet("policy/{policyId:guid}")]
    [ProducesResponseType(typeof(IEnumerable<Claim>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByPolicy(Guid policyId, CancellationToken ct) =>
        Ok(await repo.GetByPolicyIdAsync(policyId, ct));

    /// <summary>Submit a new claim.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Claim), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateClaimRequest request, CancellationToken ct)
    {
        var claim = new Claim
        {
            PolicyId = request.PolicyId,
            ClaimDate = request.ClaimDate,
            IncidentDescription = request.IncidentDescription,
            ClaimAmount = request.ClaimAmount
        };

        var created = await repo.CreateAsync(claim, ct);
        await audit.LogAsync(new AuditLog { EntityType = "Claim", EntityId = created.ClaimId, Action = "Submitted", PerformedBy = User.Identity?.Name ?? "unknown" }, ct);
        return CreatedAtAction(nameof(GetById), new { claimId = created.ClaimId }, created);
    }

    /// <summary>Update the status of a claim. Requires ClaimsAdjuster role.</summary>
    [HttpPut("{claimId:guid}/status")]
    [Authorize(Policy = InsurancePolicies.ClaimsAdjuster)]
    [ProducesResponseType(typeof(Claim), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(Guid claimId, [FromBody] UpdateClaimStatusRequest request, CancellationToken ct)
    {
        var updated = await repo.UpdateStatusAsync(claimId, request.Status, ct);
        if (updated is null) return NotFound();
        await audit.LogAsync(new AuditLog { EntityType = "Claim", EntityId = claimId, Action = $"StatusChanged:{request.Status}", PerformedBy = User.Identity?.Name ?? "unknown", Details = request.Notes }, ct);
        return Ok(updated);
    }
}
