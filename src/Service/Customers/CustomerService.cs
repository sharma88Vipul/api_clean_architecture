using Model.Dtos;
using Model.Entities;
using Model.Interfaces;
using Service.Results;

namespace Service.Customers;

public sealed class CustomerService : ICustomerService
{
    private readonly ICustomerRepository customers;

    public CustomerService(ICustomerRepository customers)
    {
        this.customers = customers;
    }

    public async Task<IReadOnlyCollection<CustomerResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await customers.GetAllAsync(cancellationToken);
        return items.Select(ToResponse).ToArray();
    }

    public async Task<Result<CustomerResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var customer = await customers.GetByIdAsync(id, cancellationToken);
        return customer is null
            ? Result<CustomerResponse>.Failure("Customer was not found.")
            : Result<CustomerResponse>.Success(ToResponse(customer));
    }

    public async Task<Result<CustomerResponse>> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result<CustomerResponse>.Failure("Name is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Email) || !request.Email.Contains('@', StringComparison.Ordinal))
        {
            return Result<CustomerResponse>.Failure("A valid email is required.");
        }

        var existing = await customers.GetByEmailAsync(request.Email, cancellationToken);
        if (existing is not null)
        {
            return Result<CustomerResponse>.Failure("A customer with this email already exists.");
        }

        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            CreatedAtUtc = DateTime.UtcNow
        };

        var saved = await customers.AddAsync(customer, cancellationToken);
        return Result<CustomerResponse>.Success(ToResponse(saved));
    }

    private static CustomerResponse ToResponse(Customer customer) =>
        new(customer.Id, customer.Name, customer.Email, customer.CreatedAtUtc);
}
