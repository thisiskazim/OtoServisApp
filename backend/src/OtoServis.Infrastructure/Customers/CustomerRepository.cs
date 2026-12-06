using Microsoft.EntityFrameworkCore;
using OtoServis.Application.Common.Pagination;
using OtoServis.Application.Customers;
using OtoServis.Application.Customers.Liste;
using OtoServis.Domain.Entities;
using OtoServis.Domain.Enums;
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
        return dbContext.Customers
            .SingleOrDefaultAsync(customer => customer.Id == id, cancellationToken);
    }

    public async Task<UpdateCustomerResult> SaveUpdateAsync(
    CancellationToken cancellationToken)
    {
        try
        {
            var saved = await dbContext.SaveWithConflictHandlingAsync(
                true, PhoneConflicts, cancellationToken);

            return saved
                ? UpdateCustomerResult.Updated
                : UpdateCustomerResult.PhoneAlreadyInUse;
        }
        catch (DbUpdateConcurrencyException)
        {
            // Kayıt yüklenmişti fakat kaydetme anında aynı serviste artık bulunamadı.
            return UpdateCustomerResult.NotFound;
        }
    }


    public async Task<CustomerSummary> GetSummaryAsync(CancellationToken cancellationToken)
    {
        var summary = await dbContext.Customers
            .GroupBy(customer => 1)
            .Select(group => new CustomerSummary(
                group.Count(),
                group.Count(customer => customer.CustomerType == CustomerType.Individual),
                group.Count(customer => customer.CustomerType == CustomerType.Corporate),
                group.Count(customer => string.IsNullOrEmpty(customer.Email))))
            .SingleOrDefaultAsync(cancellationToken);

        return summary ?? new CustomerSummary(0, 0, 0, 0);
    }

    public async Task<PagedResponse<CustomerListItem>> ListAsync(
    ListCustomersQuery query,
    CancellationToken cancellationToken)
    {
        var customers = dbContext.Customers.AsNoTracking();
        customers = query.Segment switch
        {
            CustomerSegment.Individual => customers.Where(c => c.CustomerType == CustomerType.Individual),
            CustomerSegment.Corporate => customers.Where(c => c.CustomerType == CustomerType.Corporate),
            CustomerSegment.WithoutEmail => customers.Where(c => string.IsNullOrEmpty(c.Email)),
            _ => customers
        };
        var search = query.Search?.Trim();

        if (!string.IsNullOrEmpty(search))
        {
            // Kullanıcının yazdığı %, _ ve \ karakterlerini düz metin olarak ara.
            var escapedSearch = search.Replace("\\", "\\\\")
                                      .Replace("%", "\\%")
                                      .Replace("_", "\\_");

            var pattern = $"%{escapedSearch}%";

            customers = customers.Where(customer =>
                EF.Functions.ILike(customer.FullName, pattern, "\\") ||
                EF.Functions.ILike(customer.Phone, pattern, "\\") ||
                (customer.Email != null &&
                 EF.Functions.ILike(customer.Email, pattern, "\\")));
        }

        var totalCount = await customers.CountAsync(cancellationToken);
        var offset = ((long)query.Page - 1) * query.PageSize;

        if (offset >= totalCount)
            return new PagedResponse<CustomerListItem>([], query.Page, query.PageSize, totalCount);

        var ordered = query.Order == CustomerListOrder.NewestFirst
            ? customers.OrderByDescending(customer => customer.CreatedAt)
            : customers.OrderBy(customer => customer.FullName);

        var items = await ordered
            .ThenBy(customer => customer.Id)
            .Skip((int)offset)
            .Take(query.PageSize)
            .Select(customer => new CustomerListItem(
                customer.Id,
                customer.CustomerType,
                customer.FullName,
                customer.CreatedAt,
                customer.Phone,
                customer.Email))
            .ToListAsync(cancellationToken);

        return new PagedResponse<CustomerListItem>(items, query.Page, query.PageSize, totalCount);
    }





}




