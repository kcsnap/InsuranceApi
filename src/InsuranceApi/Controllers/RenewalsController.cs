using Asp.Versioning;
using InsuranceApi.Attributes;
using InsuranceApi.Authorization;
using InsuranceApi.Core.Enums;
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
public class RenewalsController(IRenewalRepository repo, IAuditRepository audit) : ControllerBase
{
    /// <summary>Get a renewal by ID.</summary>
    [HttpGet("{renewalId:guid}")]
    [ProducesResponseType(typeof(Renewal), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid renewalId, CancellationToken ct)
    {
        var renewal = await repo.GetByIdAsync(renewalId, ct);
        return renewal is null ? NotFound() : Ok(renewal);
    }

    /// <summary>
    /// [DEPRECATED] Get all renewals for a policy (unpaginated).
    /// Use GET /api/v2/renewals/policy/{policyId} for the paginated version.
    /// </summary>
    [HttpGet("policy/{policyId:guid}")]
    [Deprecated("1.0", "Unpaginated list causes performance issues on high-volume policies. Migrate to the v2 paginated endpoint.", "/api/v2/renewals/policy/{policyId}", 2026, 9, 30)]
    [ProducesResponseType(typeof(IEnumerable<Renewal>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByPolicy(Guid policyId, CancellationToken ct) =>
        Ok(await repo.GetByPolicyIdAsync(policyId, ct));

    /// <summary>Trigger a renewal offer for a policy. Requires Underwriter role.</summary>
    [HttpPost]
    [Authorize(Policy = InsurancePolicies.Underwriter)]
    [ProducesResponseType(typeof(Renewal), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Trigger([FromBody] TriggerRenewalRequest request, CancellationToken ct)
    {
        var renewal = new Renewal
        {
            PolicyId = request.PolicyId,
            RenewalPremium = request.RenewalPremium,
            OfferDate = request.OfferDate,
            ExpiryDate = request.ExpiryDate
        };

        var created = await repo.CreateAsync(renewal, ct);
        await audit.LogAsync(new AuditLog { EntityType = "Renewal", EntityId = created.RenewalId, Action = "Triggered", PerformedBy = User.Identity?.Name ?? "unknown" }, ct);
        return CreatedAtAction(nameof(GetById), new { renewalId = created.RenewalId }, created);
    }

    /// <summary>Accept or decline a renewal offer.</summary>
    [HttpPut("{renewalId:guid}/respond")]
    [ProducesResponseType(typeof(Renewal), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Respond(Guid renewalId, [FromQuery] bool accept, CancellationToken ct)
    {
        var status = accept ? RenewalStatus.Accepted : RenewalStatus.Declined;
        var updated = await repo.UpdateStatusAsync(renewalId, status, ct);
        if (updated is null) return NotFound();
        await audit.LogAsync(new AuditLog { EntityType = "Renewal", EntityId = renewalId, Action = $"Renewal{status}", PerformedBy = User.Identity?.Name ?? "unknown" }, ct);
        return Ok(updated);
    }
}
