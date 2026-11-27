using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Application.Auth.Login
{
    public interface ILoginRepository
    {
        Task<LoginAccount?> FindByEmailAsync(
            string normalizedEmail,
            CancellationToken cancellationToken);
    }
}
