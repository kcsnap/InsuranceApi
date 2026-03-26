using System.Collections.Concurrent;
using InsuranceApi.Core.Interfaces;
using InsuranceApi.Core.Models;

namespace InsuranceApi.Infrastructure.Repositories;

public class InMemoryAuditRepository : IAuditRepository
{
    private readonly ConcurrentBag<AuditLog> _store = [];

    public Task<IReadOnlyList<AuditLog>> GetAllAsync(int page, int pageSize, CancellationToken ct = default)
    {
        var result = _store.OrderByDescending(a => a.Timestamp)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();
        return Task.FromResult<IReadOnlyList<AuditLog>>(result);
    }

    public Task<IReadOnlyList<AuditLog>> GetByEntityAsync(string entityType, Guid entityId, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<AuditLog>>(
            _store.Where(a => a.EntityType == entityType && a.EntityId == entityId)
                  .OrderByDescending(a => a.Timestamp)
                  .ToList());

    public Task LogAsync(AuditLog entry, CancellationToken ct = default)
    {
        entry.AuditId = Guid.NewGuid();
        entry.Timestamp = DateTimeOffset.UtcNow;
        _store.Add(entry);
        return Task.CompletedTask;
    }
}
