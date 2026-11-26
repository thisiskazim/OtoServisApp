using OtoServis.Domain.Entities;

namespace OtoServis.Application.Auth.Register;

public interface ITenantRegistrationRepository
{
    Task<RegisterTenantResult> AddAsync(
        Tenant tenant,
        User user,
        CancellationToken cancellationToken);
}
