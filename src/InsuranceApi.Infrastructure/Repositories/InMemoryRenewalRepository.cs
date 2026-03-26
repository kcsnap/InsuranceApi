using System.Collections.Concurrent;
using InsuranceApi.Core.Enums;
using InsuranceApi.Core.Interfaces;
using InsuranceApi.Core.Models;

namespace InsuranceApi.Infrastructure.Repositories;

public class InMemoryRenewalRepository : IRenewalRepository
{
    private readonly ConcurrentDictionary<Guid, Renewal> _store = new();

    public Task<Renewal?> GetByIdAsync(Guid renewalId, CancellationToken ct = default) =>
        Task.FromResult(_store.TryGetValue(renewalId, out var r) ? r : null);

    public Task<IReadOnlyList<Renewal>> GetByPolicyIdAsync(Guid policyId, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Renewal>>(_store.Values.Where(r => r.PolicyId == policyId).ToList());

    public Task<Renewal> CreateAsync(Renewal renewal, CancellationToken ct = default)
    {
        renewal.RenewalId = Guid.NewGuid();
        renewal.Status = RenewalStatus.Pending;
        renewal.CreatedAt = DateTimeOffset.UtcNow;
        renewal.UpdatedAt = DateTimeOffset.UtcNow;
        _store[renewal.RenewalId] = renewal;
        return Task.FromResult(renewal);
    }

    public Task<Renewal?> UpdateStatusAsync(Guid renewalId, RenewalStatus status, CancellationToken ct = default)
    {
        if (!_store.TryGetValue(renewalId, out var renewal)) return Task.FromResult<Renewal?>(null);
        renewal.Status = status;
        renewal.UpdatedAt = DateTimeOffset.UtcNow;
        return Task.FromResult<Renewal?>(renewal);
    }
}
