using System.Collections.Concurrent;
using InsuranceApi.Core.Interfaces;
using InsuranceApi.Core.Models;

namespace InsuranceApi.Infrastructure.Repositories;

public class InMemoryVehicleRepository : IVehicleRepository
{
    private readonly ConcurrentDictionary<Guid, Vehicle> _store = new();

    public Task<Vehicle?> GetByIdAsync(Guid vehicleId, CancellationToken ct = default) =>
        Task.FromResult(_store.TryGetValue(vehicleId, out var v) ? v : null);

    public Task<IReadOnlyList<Vehicle>> GetByPolicyIdAsync(Guid policyId, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Vehicle>>(_store.Values.Where(v => v.PolicyId == policyId).ToList());

    public Task<Vehicle> CreateAsync(Vehicle vehicle, CancellationToken ct = default)
    {
        vehicle.VehicleId = Guid.NewGuid();
        vehicle.CreatedAt = DateTimeOffset.UtcNow;
        _store[vehicle.VehicleId] = vehicle;
        return Task.FromResult(vehicle);
    }

    public Task<bool> DeleteAsync(Guid vehicleId, CancellationToken ct = default) =>
        Task.FromResult(_store.TryRemove(vehicleId, out _));
}
