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
[Authorize(Policy = InsurancePolicies.Underwriter)]
public class PremiumsController(IPremiumRepository repo, IAuditRepository audit) : ControllerBase
{
    /// <summary>Get the premium record for a policy.</summary>
    [HttpGet("{policyId:guid}")]
    [ProducesResponseType(typeof(Premium), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByPolicy(Guid policyId, CancellationToken ct)
    {
        var premium = await repo.GetByPolicyIdAsync(policyId, ct);
        return premium is null ? NotFound() : Ok(premium);
    }

    /// <summary>Calculate and store a premium quote for a policy.</summary>
    [HttpPost("quote")]
    [ProducesResponseType(typeof(Premium), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Quote([FromBody] PremiumQuoteRequest request, CancellationToken ct)
    {
        var baseAmount = request.VehicleValue * 0.03m;
        var riskLoading = request.ClaimsInLastFiveYears * 0.1m * baseAmount;
        if (request.DriverAge < 25) riskLoading += baseAmount * 0.25m;

        var premium = new Premium
        {
            PolicyId = request.CustomerId,
            BaseAmount = baseAmount,
            RiskLoading = riskLoading,
            Amount = baseAmount + riskLoading,
            Frequency = request.Frequency,
            NextDueDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(1))
        };

        var created = await repo.CreateAsync(premium, ct);
        await audit.LogAsync(new AuditLog { EntityType = "Premium", EntityId = created.PremiumId, Action = "Quoted", PerformedBy = User.Identity?.Name ?? "unknown" }, ct);
        return CreatedAtAction(nameof(GetByPolicy), new { policyId = created.PolicyId }, created);
    }
}
