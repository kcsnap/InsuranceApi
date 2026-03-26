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
public class EndorsementsController(IEndorsementRepository repo, IAuditRepository audit) : ControllerBase
{
    /// <summary>Get all endorsements for a policy.</summary>
    [HttpGet("policy/{policyId:guid}")]
    [ProducesResponseType(typeof(IEnumerable<Endorsement>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByPolicy(Guid policyId, CancellationToken ct) =>
        Ok(await repo.GetByPolicyIdAsync(policyId, ct));

    /// <summary>Get a specific endorsement by ID.</summary>
    [HttpGet("{endorsementId:guid}")]
    [ProducesResponseType(typeof(Endorsement), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid endorsementId, CancellationToken ct)
    {
        var endorsement = await repo.GetByIdAsync(endorsementId, ct);
        return endorsement is null ? NotFound() : Ok(endorsement);
    }

    /// <summary>Add an endorsement to a policy (e.g. roadside assistance, rental cover).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Endorsement), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Add([FromBody] AddEndorsementRequest request, CancellationToken ct)
    {
        var endorsement = new Endorsement
        {
            PolicyId = request.PolicyId,
            Name = request.Name,
            Description = request.Description,
            AdditionalPremium = request.AdditionalPremium,
            EffectiveDate = request.EffectiveDate
        };

        var created = await repo.CreateAsync(endorsement, ct);
        await audit.LogAsync(new AuditLog { EntityType = "Endorsement", EntityId = created.EndorsementId, Action = "Added", PerformedBy = User.Identity?.Name ?? "unknown" }, ct);
        return CreatedAtAction(nameof(GetById), new { endorsementId = created.EndorsementId }, created);
    }

    /// <summary>Remove an endorsement from a policy.</summary>
    [HttpDelete("{endorsementId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remove(Guid endorsementId, CancellationToken ct)
    {
        var removed = await repo.RemoveAsync(endorsementId, ct);
        if (!removed) return NotFound();
        await audit.LogAsync(new AuditLog { EntityType = "Endorsement", EntityId = endorsementId, Action = "Removed", PerformedBy = User.Identity?.Name ?? "unknown" }, ct);
        return NoContent();
    }
}
