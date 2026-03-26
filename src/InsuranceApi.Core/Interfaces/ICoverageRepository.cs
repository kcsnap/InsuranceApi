using InsuranceApi.Core.Enums;
using InsuranceApi.Core.Models;

namespace InsuranceApi.Core.Interfaces;

public interface ICoverageRepository
{
    Task<IReadOnlyList<Coverage>> GetByPolicyTypeAsync(PolicyType policyType, CancellationToken ct = default);
    Task<Coverage?> GetByIdAsync(Guid coverageId, CancellationToken ct = default);
}
