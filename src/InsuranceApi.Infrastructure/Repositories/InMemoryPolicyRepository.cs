using System.Collections.Concurrent;
using InsuranceApi.Core.Interfaces;
using InsuranceApi.Core.Models;
using InsuranceApi.Core.Models.Responses;

namespace InsuranceApi.Infrastructure.Repositories;

public class InMemoryPolicyRepository : IPolicyRepository
{
    private readonly ConcurrentDictionary<Guid, Policy> _store = new();

    public Task<PagedResult<Policy>> GetAllAsync(int page, int pageSize, CancellationToken ct = default)
    {
        var all = _store.Values.OrderBy(p => p.CreatedAt).ToList();
        var items = all.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return Task.FromResult(new PagedResult<Policy>
        {
            Items = items,
            TotalCount = all.Count,
            Page = page,
            PageSize = pageSize
        });
    }

    public Task<Policy?> GetByIdAsync(Guid policyId, CancellationToken ct = default) =>
        Task.FromResult(_store.TryGetValue(policyId, out var p) ? p : null);

    public Task<Policy> CreateAsync(Policy policy, CancellationToken ct = default)
    {
        policy.PolicyId = Guid.NewGuid();
        policy.CreatedAt = DateTimeOffset.UtcNow;
        policy.UpdatedAt = DateTimeOffset.UtcNow;
        policy.PolicyNumber = $"POL-{policy.PolicyId.ToString()[..8].ToUpper()}";
        _store[policy.PolicyId] = policy;
        return Task.FromResult(policy);
    }

    public Task<Policy?> UpdateAsync(Policy policy, CancellationToken ct = default)
    {
        if (!_store.ContainsKey(policy.PolicyId)) return Task.FromResult<Policy?>(null);
        policy.UpdatedAt = DateTimeOffset.UtcNow;
        _store[policy.PolicyId] = policy;
        return Task.FromResult<Policy?>(policy);
    }

    public Task<bool> DeleteAsync(Guid policyId, CancellationToken ct = default) =>
        Task.FromResult(_store.TryRemove(policyId, out _));
}
