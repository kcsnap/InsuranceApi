using InsuranceApi.Core.Models;

namespace InsuranceApi.Core.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(Guid customerId, CancellationToken ct = default);
    Task<Customer> CreateAsync(Customer customer, CancellationToken ct = default);
    Task<Customer?> UpdateAsync(Customer customer, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid customerId, CancellationToken ct = default);
}
