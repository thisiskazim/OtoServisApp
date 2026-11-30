using Microsoft.EntityFrameworkCore;
using OtoServis.Application.Customers;
using OtoServis.Domain.Entities;
using OtoServis.Infrastructure.Persistence;

namespace OtoServis.Infrastructure.Customers;

public sealed class CustomerRepository(OtoServisDbContext dbContext) : ICustomerRepository
{
    private static readonly Dictionary<string, bool> PhoneConflicts = new()
    {
        ["IX_Customers_TenantId_Phone"] = false
    };

    public Task<bool> TryAddAsync(Customer customer, CancellationToken cancellationToken)
    {
        dbContext.Customers.Add(customer);
        return dbContext.SaveWithConflictHandlingAsync(true, PhoneConflicts, cancellationToken);
    }

    public Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return dbContext.Customers.AsNoTracking()
            .SingleOrDefaultAsync(customer => customer.Id == id, cancellationToken);
    }
}
