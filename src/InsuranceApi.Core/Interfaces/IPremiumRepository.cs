using InsuranceApi.Core.Models;

namespace InsuranceApi.Core.Interfaces;

public interface IPremiumRepository
{
    Task<Premium?> GetByPolicyIdAsync(Guid policyId, CancellationToken ct = default);
    Task<Premium> CreateAsync(Premium premium, CancellationToken ct = default);
}
