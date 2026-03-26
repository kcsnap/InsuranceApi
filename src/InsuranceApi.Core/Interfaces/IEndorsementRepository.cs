using InsuranceApi.Core.Models;

namespace InsuranceApi.Core.Interfaces;

public interface IEndorsementRepository
{
    Task<IReadOnlyList<Endorsement>> GetByPolicyIdAsync(Guid policyId, CancellationToken ct = default);
    Task<Endorsement?> GetByIdAsync(Guid endorsementId, CancellationToken ct = default);
    Task<Endorsement> CreateAsync(Endorsement endorsement, CancellationToken ct = default);
    Task<bool> RemoveAsync(Guid endorsementId, CancellationToken ct = default);
}
