using System.Collections.Concurrent;
using InsuranceApi.Core.Interfaces;
using InsuranceApi.Core.Models;

namespace InsuranceApi.Infrastructure.Repositories;

public class InMemoryCustomerRepository : ICustomerRepository
{
    private readonly ConcurrentDictionary<Guid, Customer> _store = new();

    public Task<Customer?> GetByIdAsync(Guid customerId, CancellationToken ct = default) =>
        Task.FromResult(_store.TryGetValue(customerId, out var c) ? c : null);

    public Task<Customer> CreateAsync(Customer customer, CancellationToken ct = default)
    {
        customer.CustomerId = Guid.NewGuid();
        customer.CreatedAt = DateTimeOffset.UtcNow;
        _store[customer.CustomerId] = customer;
        return Task.FromResult(customer);
    }

    public Task<Customer?> UpdateAsync(Customer customer, CancellationToken ct = default)
    {
        if (!_store.ContainsKey(customer.CustomerId)) return Task.FromResult<Customer?>(null);
        _store[customer.CustomerId] = customer;
        return Task.FromResult<Customer?>(customer);
    }

    public Task<bool> DeleteAsync(Guid customerId, CancellationToken ct = default) =>
        Task.FromResult(_store.TryRemove(customerId, out _));
}
