using OtoServis.Application.Auth.Register;
using OtoServis.Domain.Entities;
using OtoServis.Infrastructure.Persistence;

namespace OtoServis.Infrastructure.Auth.Register;

public sealed class TenantRegistrationRepository : ITenantRegistrationRepository
{
    private static readonly Dictionary<string, RegisterTenantResult> RegistrationConflicts = new()
    {
        ["IX_Users_NormalizedEmail"] = RegisterTenantResult.EmailAlreadyInUse,
        ["IX_Tenants_Subdomain"] = RegisterTenantResult.SubdomainAlreadyInUse
    };

    private readonly OtoServisDbContext _dbContext;
            
    public TenantRegistrationRepository(OtoServisDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<RegisterTenantResult> AddAsync(
        Tenant tenant,
        User user,              
        CancellationToken cancellationToken)
    {
        _dbContext.Tenants.Add(tenant);
        _dbContext.Users.Add(user);

        return _dbContext.SaveWithConflictHandlingAsync(
            RegisterTenantResult.Created, RegistrationConflicts, cancellationToken);
    }
}
