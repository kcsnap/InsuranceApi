using InsuranceApi.Core.Enums;
using InsuranceApi.Core.Models;

namespace InsuranceApi.Core.Interfaces;

public interface IRenewalRepository
{
    Task<Renewal?> GetByIdAsync(Guid renewalId, CancellationToken ct = default);
    Task<IReadOnlyList<Renewal>> GetByPolicyIdAsync(Guid policyId, CancellationToken ct = default);
    Task<Renewal> CreateAsync(Renewal renewal, CancellationToken ct = default);
    Task<Renewal?> UpdateStatusAsync(Guid renewalId, RenewalStatus status, CancellationToken ct = default);
}
