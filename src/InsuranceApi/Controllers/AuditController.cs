using Asp.Versioning;
using InsuranceApi.Authorization;
using InsuranceApi.Core.Interfaces;
using InsuranceApi.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InsuranceApi.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(Policy = InsurancePolicies.AdminOnly)]
public class AuditController(IAuditRepository repo) : ControllerBase
{
    /// <summary>Retrieve a paginated audit log of all state-changing operations.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AuditLog>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 50, CancellationToken ct = default) =>
        Ok(await repo.GetAllAsync(page, pageSize, ct));

    /// <summary>Get the audit trail for a specific entity.</summary>
    [HttpGet("{entityType}/{entityId:guid}")]
    [ProducesResponseType(typeof(IEnumerable<AuditLog>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByEntity(string entityType, Guid entityId, CancellationToken ct) =>
        Ok(await repo.GetByEntityAsync(entityType, entityId, ct));
}
