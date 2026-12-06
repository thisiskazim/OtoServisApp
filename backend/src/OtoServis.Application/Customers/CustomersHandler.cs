using OtoServis.Application.Auth;
using OtoServis.Application.Common.Pagination;
using OtoServis.Application.Customers.Liste;
using OtoServis.Domain.Entities;
using OtoServis.Domain.Enums;

namespace OtoServis.Application.Customers;

public sealed class CustomersHandler(ICustomerRepository customerRepository, ICurrentTenant currentTenant)
{
    public async Task<CustomerResponse?> TryAddAsync(CustomerRequest request, CancellationToken cancellationToken)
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

    public async Task<UpdateCustomerResult> UpdateAsync(
    Guid id,
    CustomerRequest request,
    CancellationToken cancellationToken)
    {
        var customer = await customerRepository.GetByIdAsync(id, cancellationToken);

        if (customer is null)
            return UpdateCustomerResult.NotFound;

        var isCorporate = request.CustomerType == CustomerType.Corporate;

        customer.UpdateInformation(
            customerType: request.CustomerType,
            fullName: request.FullName,
            phone: request.Phone,
            secondaryPhone: request.SecondaryPhone,
            email: request.Email,
            address: request.Address,
            taxOffice: isCorporate ? request.TaxOffice : null,
            taxNumber: isCorporate ? request.TaxNumber : null,
            notes: request.Notes);

        return await customerRepository.SaveUpdateAsync(cancellationToken);
    }

    public Task<CustomerSummary> GetSummaryAsync(CancellationToken cancellationToken) =>
        customerRepository.GetSummaryAsync(cancellationToken);

    public Task<PagedResponse<CustomerListItem>> ListAsync(
    ListCustomersQuery query,
    CancellationToken cancellationToken)
    {
        return customerRepository.ListAsync(query, cancellationToken);
    }
}
