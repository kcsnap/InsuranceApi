using System.Collections.Concurrent;
using InsuranceApi.Core.Enums;
using InsuranceApi.Core.Interfaces;
using InsuranceApi.Core.Models;

namespace InsuranceApi.Infrastructure.Repositories;

public class InMemoryClaimRepository : IClaimRepository
{
    private readonly ConcurrentDictionary<Guid, Claim> _store = new();

    public Task<Claim?> GetByIdAsync(Guid claimId, CancellationToken ct = default) =>
        Task.FromResult(_store.TryGetValue(claimId, out var c) ? c : null);

    public Task<IReadOnlyList<Claim>> GetByPolicyIdAsync(Guid policyId, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Claim>>(_store.Values.Where(c => c.PolicyId == policyId).ToList());

    public Task<Claim> CreateAsync(Claim claim, CancellationToken ct = default)
    {
        claim.ClaimId = Guid.NewGuid();
        claim.Status = ClaimStatus.Submitted;
        claim.CreatedAt = DateTimeOffset.UtcNow;
        claim.UpdatedAt = DateTimeOffset.UtcNow;
        _store[claim.ClaimId] = claim;
        return Task.FromResult(claim);
    }

    public Task<Claim?> UpdateStatusAsync(Guid claimId, ClaimStatus status, CancellationToken ct = default)
    {
        if (!_store.TryGetValue(claimId, out var claim)) return Task.FromResult<Claim?>(null);
        claim.Status = status;
        claim.UpdatedAt = DateTimeOffset.UtcNow;
        return Task.FromResult<Claim?>(claim);
    }
}
