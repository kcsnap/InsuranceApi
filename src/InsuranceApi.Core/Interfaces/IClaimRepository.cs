using InsuranceApi.Core.Enums;
using InsuranceApi.Core.Models;

namespace InsuranceApi.Core.Interfaces;

public interface IClaimRepository
{
    Task<Claim?> GetByIdAsync(Guid claimId, CancellationToken ct = default);
    Task<IReadOnlyList<Claim>> GetByPolicyIdAsync(Guid policyId, CancellationToken ct = default);
    Task<Claim> CreateAsync(Claim claim, CancellationToken ct = default);
    Task<Claim?> UpdateStatusAsync(Guid claimId, ClaimStatus status, CancellationToken ct = default);
}
