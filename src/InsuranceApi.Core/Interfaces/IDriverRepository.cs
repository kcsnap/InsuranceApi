using InsuranceApi.Core.Models;

namespace InsuranceApi.Core.Interfaces;

public interface IDriverRepository
{
    Task<Driver?> GetByIdAsync(Guid driverId, CancellationToken ct = default);
    Task<Driver> CreateAsync(Driver driver, CancellationToken ct = default);
    Task<bool> LicenceExistsAsync(string licenceNumber, CancellationToken ct = default);
}
