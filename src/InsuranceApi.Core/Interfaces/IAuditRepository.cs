using InsuranceApi.Core.Models;

namespace InsuranceApi.Core.Interfaces;

public interface IAuditRepository
{
    Task<IReadOnlyList<AuditLog>> GetAllAsync(int page, int pageSize, CancellationToken ct = default);
    Task<IReadOnlyList<AuditLog>> GetByEntityAsync(string entityType, Guid entityId, CancellationToken ct = default);
    Task LogAsync(AuditLog entry, CancellationToken ct = default);
}
