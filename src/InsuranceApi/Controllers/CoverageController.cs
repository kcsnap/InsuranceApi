using Asp.Versioning;
using InsuranceApi.Attributes;
using InsuranceApi.Authorization;
using InsuranceApi.Core.Enums;
using InsuranceApi.Core.Interfaces;
using InsuranceApi.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InsuranceApi.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(Policy = InsurancePolicies.PolicyHolder)]
public class CoverageController(ICoverageRepository repo) : ControllerBase
{
    /// <summary>Get all available coverage types for a policy type.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Coverage>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByPolicyType([FromQuery] PolicyType policyType, CancellationToken ct) =>
        Ok(await repo.GetByPolicyTypeAsync(policyType, ct));

    /// <summary>Get a specific coverage option by ID.</summary>
    [HttpGet("{coverageId:guid}")]
    [ProducesResponseType(typeof(Coverage), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid coverageId, CancellationToken ct)
    {
        var coverage = await repo.GetByIdAsync(coverageId, ct);
        return coverage is null ? NotFound() : Ok(coverage);
    }

    /// <summary>
    /// [DEPRECATED] Get coverage summary — use GET /coverage?policyType= instead.
    /// </summary>
    [HttpGet("summary")]
    [Deprecated("1.0", "Use GET /api/v1/coverage?policyType= for a filtered list.", "/api/v1/coverage", 2026, 9, 1)]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSummary(CancellationToken ct)
    {
        var all = await Task.WhenAll(
            Enum.GetValues<PolicyType>().Select(pt => repo.GetByPolicyTypeAsync(pt, ct)));

        return Ok(new { totalCoverageTypes = all.Sum(a => a.Count), policyTypes = Enum.GetNames<PolicyType>() });
    }
}
