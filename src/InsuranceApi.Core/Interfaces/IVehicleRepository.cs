using InsuranceApi.Core.Models;

namespace InsuranceApi.Core.Interfaces;

public interface IVehicleRepository
{
    Task<Vehicle?> GetByIdAsync(Guid vehicleId, CancellationToken ct = default);
    Task<IReadOnlyList<Vehicle>> GetByPolicyIdAsync(Guid policyId, CancellationToken ct = default);
    Task<Vehicle> CreateAsync(Vehicle vehicle, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid vehicleId, CancellationToken ct = default);
}
