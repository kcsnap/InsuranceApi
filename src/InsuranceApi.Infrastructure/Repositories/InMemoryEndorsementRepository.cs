using System.Collections.Concurrent;
using InsuranceApi.Core.Interfaces;
using InsuranceApi.Core.Models;

namespace InsuranceApi.Infrastructure.Repositories;

public class InMemoryEndorsementRepository : IEndorsementRepository
{
    private readonly ConcurrentDictionary<Guid, Endorsement> _store = new();

    public Task<IReadOnlyList<Endorsement>> GetByPolicyIdAsync(Guid policyId, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Endorsement>>(_store.Values.Where(e => e.PolicyId == policyId).ToList());

    public Task<Endorsement?> GetByIdAsync(Guid endorsementId, CancellationToken ct = default) =>
        Task.FromResult(_store.TryGetValue(endorsementId, out var e) ? e : null);

    public Task<Endorsement> CreateAsync(Endorsement endorsement, CancellationToken ct = default)
    {
        endorsement.EndorsementId = Guid.NewGuid();
        endorsement.IsActive = true;
        _store[endorsement.EndorsementId] = endorsement;
        return Task.FromResult(endorsement);
    }

    public Task<bool> RemoveAsync(Guid endorsementId, CancellationToken ct = default)
    {
        if (!_store.TryGetValue(endorsementId, out var e)) return Task.FromResult(false);
        e.IsActive = false;
        return Task.FromResult(true);
    }
}
