using OtoServis.Domain.Entities;

namespace OtoServis.Application.Customers;

public interface ICustomerRepository
{
    /// <returns>Aynı serviste telefon zaten kayıtlıysa false döner.</returns>
    Task<bool> TryAddAsync(Customer customer, CancellationToken cancellationToken);
    Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<UpdateCustomerResult> SaveUpdateAsync(CancellationToken cancellationToken);

}
