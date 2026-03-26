using System.Collections.Concurrent;
using InsuranceApi.Core.Interfaces;
using InsuranceApi.Core.Models;

namespace InsuranceApi.Infrastructure.Repositories;

public class InMemoryPremiumRepository : IPremiumRepository
{
    private readonly ConcurrentDictionary<Guid, Premium> _store = new();

    public Task<Premium?> GetByPolicyIdAsync(Guid policyId, CancellationToken ct = default) =>
        Task.FromResult(_store.Values.FirstOrDefault(p => p.PolicyId == policyId));

    public Task<Premium> CreateAsync(Premium premium, CancellationToken ct = default)
    {
        premium.PremiumId = Guid.NewGuid();
        _store[premium.PremiumId] = premium;
        return Task.FromResult(premium);
    }
}
