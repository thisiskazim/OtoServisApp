using OtoServis.Domain.Entities;
using OtoServis.Domain.Enums;

namespace OtoServis.Application.Customers;

public sealed record CustomerResponse(
    Guid Id,
    CustomerType CustomerType,
    string FullName,
    string Phone,
    string? SecondaryPhone,
    string? Email,
    string? Address,
    string? TaxOffice,
    string? TaxNumber,
    string? Notes)
{
    internal static CustomerResponse From(Customer customer) => new(
        customer.Id, customer.CustomerType, customer.FullName, customer.Phone,
        customer.SecondaryPhone, customer.Email, customer.Address,
        customer.TaxOffice, customer.TaxNumber, customer.Notes);
}
