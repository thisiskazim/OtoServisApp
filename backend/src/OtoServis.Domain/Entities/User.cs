using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Domain.Entities
{
    public sealed class User:TenantBaseEntity
    {
        public string FullName { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string NormalizedEmail { get; private set; } = string.Empty;
        public string Phone { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;

        private User()
        {
        }

        public User(
            Guid tenantId,
            string fullName,
            string email,
            string phone,
            string passwordHash)
            : base(tenantId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
            ArgumentException.ThrowIfNullOrWhiteSpace(email);
            ArgumentException.ThrowIfNullOrWhiteSpace(phone);
            ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

            FullName = fullName.Trim();
            Email = email.Trim();
            NormalizedEmail = Email.ToUpperInvariant();
            Phone = phone.Trim();
            PasswordHash = passwordHash;

     
        }

        public void UpdateProfile(string fullName, string phone)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
            ArgumentException.ThrowIfNullOrWhiteSpace(phone);

            FullName = fullName.Trim();
            Phone = phone.Trim();

            MarkUpdated();
        }

        public void ChangePasswordHash(string passwordHash)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

            PasswordHash = passwordHash;
            MarkUpdated();
        }


    }
}

