using OtoServis.Application.Auth;
using OtoServis.Domain.Entities;

namespace OtoServis.Application.Customers;

public sealed class CustomersHandler(ICustomerRepository customerRepository, ICurrentTenant currentTenant)
{
    public async Task<CustomerResponse?> HandleAsync(CustomerRequest request, CancellationToken cancellationToken)
    {
        var tenantId = currentTenant.TenantId
            ?? throw new InvalidOperationException("Müşteri oluşturmak için servis kimliği gereklidir.");

        var customer = new Customer(
            tenantId, request.CustomerType, request.FullName, request.Phone,
            request.SecondaryPhone, request.Email, request.Address,
            request.TaxOffice, request.TaxNumber, request.Notes);

        var created = await customerRepository.TryAddAsync(customer, cancellationToken);
        return created ? CustomerResponse.From(customer) : null;
    }

    public async Task<CustomerResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var customer = await customerRepository.GetByIdAsync(id, cancellationToken);
        return customer is null ? null : CustomerResponse.From(customer);
    }
}
