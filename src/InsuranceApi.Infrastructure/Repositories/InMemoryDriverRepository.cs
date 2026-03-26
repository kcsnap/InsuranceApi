using System.Collections.Concurrent;
using InsuranceApi.Core.Interfaces;
using InsuranceApi.Core.Models;

namespace InsuranceApi.Infrastructure.Repositories;

public class InMemoryDriverRepository : IDriverRepository
{
    private readonly ConcurrentDictionary<Guid, Driver> _store = new();

    public Task<Driver?> GetByIdAsync(Guid driverId, CancellationToken ct = default) =>
        Task.FromResult(_store.TryGetValue(driverId, out var d) ? d : null);

    public Task<Driver> CreateAsync(Driver driver, CancellationToken ct = default)
    {
        driver.DriverId = Guid.NewGuid();
        driver.CreatedAt = DateTimeOffset.UtcNow;
        _store[driver.DriverId] = driver;
        return Task.FromResult(driver);
    }

    public Task<bool> LicenceExistsAsync(string licenceNumber, CancellationToken ct = default) =>
        Task.FromResult(_store.Values.Any(d => d.LicenceNumber == licenceNumber));
}
