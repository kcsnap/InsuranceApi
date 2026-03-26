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
public class CustomersController(ICustomerRepository repo, IAuditRepository audit) : ControllerBase
{
    /// <summary>Get a customer (policyholder) by ID.</summary>
    [HttpGet("{customerId:guid}")]
    [ProducesResponseType(typeof(Customer), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid customerId, CancellationToken ct)
    {
        var customer = await repo.GetByIdAsync(customerId, ct);
        return customer is null ? NotFound() : Ok(customer);
    }

    /// <summary>Create a new customer record.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Customer), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateCustomerRequest request, CancellationToken ct)
    {
        var customer = new Customer
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            Address = new Address
            {
                Line1 = request.AddressLine1,
                Line2 = request.AddressLine2,
                City = request.City,
                County = request.County,
                Postcode = request.Postcode,
                Country = request.Country
            }
        };

        var created = await repo.CreateAsync(customer, ct);
        await audit.LogAsync(new AuditLog { EntityType = "Customer", EntityId = created.CustomerId, Action = "Created", PerformedBy = User.Identity?.Name ?? "unknown" }, ct);
        return CreatedAtAction(nameof(GetById), new { customerId = created.CustomerId }, created);
    }

    /// <summary>Delete a customer record.</summary>
    [HttpDelete("{customerId:guid}")]
    [Authorize(Policy = InsurancePolicies.AdminOnly)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid customerId, CancellationToken ct)
    {
        var deleted = await repo.DeleteAsync(customerId, ct);
        if (!deleted) return NotFound();
        await audit.LogAsync(new AuditLog { EntityType = "Customer", EntityId = customerId, Action = "Deleted", PerformedBy = User.Identity?.Name ?? "unknown" }, ct);
        return NoContent();
    }
}
