using Microsoft.EntityFrameworkCore;
using OtoServis.Application.Customers;
using OtoServis.Domain.Entities;

namespace OtoServis.Infrastructure.Customers;

public sealed class CustomerRepository(OtoServisDbContext dbContext) : ICustomerRepository
{
    public async Task AddAsync(Customer customer, CancellationToken cancellationToken)
    {
        dbContext.Customers.Add(customer);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return dbContext.Customers.AsNoTracking()
            .SingleOrDefaultAsync(customer => customer.Id == id, cancellationToken);
    }
}
