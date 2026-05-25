using Model.Dtos;
using Service.Results;

namespace Service.Customers;

public interface ICustomerService
{
    Task<IReadOnlyCollection<CustomerResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result<CustomerResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<CustomerResponse>> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken = default);
}
