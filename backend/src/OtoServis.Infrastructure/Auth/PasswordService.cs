using Microsoft.AspNetCore.Identity;
using OtoServis.Application.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Infrastructure.Auth
{
    public sealed class PasswordService:IPasswordService
    {
        private readonly PasswordHasher<object> _hasher = new();
        private static readonly object UserContext = new();

        public string HashPassword(string password)
        {
            return _hasher.HashPassword(UserContext, password);
        }

        public bool VerifyPassword(string password, string passwordHash)
        {
            try
            {
                var result = _hasher.VerifyHashedPassword(
                    UserContext, passwordHash, password);

                return result is PasswordVerificationResult.Success
                    or PasswordVerificationResult.SuccessRehashNeeded;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
