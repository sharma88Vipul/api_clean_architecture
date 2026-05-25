using System.Collections.Concurrent;
using Model.Entities;
using Model.Interfaces;

namespace Database.Repositories;

public sealed class InMemoryCustomerRepository : ICustomerRepository
{
    private readonly ConcurrentDictionary<Guid, Customer> customers = new();

    public Task<IReadOnlyCollection<Customer>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<Customer> result = customers.Values.OrderBy(customer => customer.Name).ToArray();
        return Task.FromResult(result);
    }

    public Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        customers.TryGetValue(id, out var customer);
        return Task.FromResult(customer);
    }

    public Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var customer = customers.Values.FirstOrDefault(item =>
            string.Equals(item.Email, email.Trim(), StringComparison.OrdinalIgnoreCase));

        return Task.FromResult(customer);
    }

    public Task<Customer> AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        customers[customer.Id] = customer;
        return Task.FromResult(customer);
    }
}
