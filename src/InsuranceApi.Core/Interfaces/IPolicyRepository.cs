using InsuranceApi.Core.Models;
using InsuranceApi.Core.Models.Responses;

namespace InsuranceApi.Core.Interfaces;

public interface IPolicyRepository
{
    Task<PagedResult<Policy>> GetAllAsync(int page, int pageSize, CancellationToken ct = default);
    Task<Policy?> GetByIdAsync(Guid policyId, CancellationToken ct = default);
    Task<Policy> CreateAsync(Policy policy, CancellationToken ct = default);
    Task<Policy?> UpdateAsync(Policy policy, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid policyId, CancellationToken ct = default);
}
