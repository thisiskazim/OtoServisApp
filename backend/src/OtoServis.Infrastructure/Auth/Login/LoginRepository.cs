using Microsoft.EntityFrameworkCore;
using OtoServis.Application.Auth.Login;
using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Infrastructure.Auth.Login
{
    public sealed class LoginRepository: ILoginRepository
    {
        private readonly OtoServisDbContext _dbContext;

        public LoginRepository(OtoServisDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<LoginAccount?> FindByEmailAsync(
      string normalizedEmail,
      CancellationToken cancellationToken)
        {
            var query =
                from user in _dbContext.Users.IgnoreQueryFilters([OtoServisDbContext.TenantFilterName])
                join tenant in _dbContext.Tenants on user.TenantId equals tenant.Id
                where user.NormalizedEmail == normalizedEmail
                select new LoginAccount(
                    user.Id,
                    tenant.Id,
                    user.PasswordHash,
                    user.IsActive,
                    tenant.IsActive);

            return query.SingleOrDefaultAsync(cancellationToken);
        }
    }
}
