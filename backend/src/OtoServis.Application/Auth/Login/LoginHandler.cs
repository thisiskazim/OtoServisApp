using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Application.Auth.Login
{
    public sealed class LoginHandler(
     ILoginRepository accounts,
     IPasswordService passwords)
    {
        public async Task<LoginAccount?> HandleAsync(
            LoginRequest request,
            CancellationToken cancellationToken)
        {
            var normalizedEmail = request.Email.Trim().ToUpperInvariant();

            var account = await accounts.FindByEmailAsync(
                normalizedEmail, cancellationToken);    

            if (account is null)
                return null;

            var passwordMatches = passwords.VerifyPassword(
                request.Password, account.PasswordHash);

            if (!passwordMatches || !account.UserIsActive || !account.TenantIsActive)
                return null;

            return account;
        }
    }
}
