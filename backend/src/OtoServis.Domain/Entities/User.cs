using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Domain.Entities
{
    public sealed class User
    {
        public Guid Id { get; private set; }
        public Guid TenantId { get; private set; }

        public string FullName { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string NormalizedEmail { get; private set; } = string.Empty;
        public string Phone { get; private set; } = string.Empty;

        public string PasswordHash { get; private set; } = string.Empty;

        public bool IsActive { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }

        private User()
        {
        }

        public User(
            Guid tenantId,
            string fullName,
            string email,
            string phone,
            string passwordHash)
        {
            if (tenantId == Guid.Empty)
            {
                throw new ArgumentException(
                    "İşletme kimliği boş olamaz.",
                    nameof(tenantId));
            }

            ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
            ArgumentException.ThrowIfNullOrWhiteSpace(email);
            ArgumentException.ThrowIfNullOrWhiteSpace(phone);
            ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

            Id = Guid.NewGuid();
            TenantId = tenantId;

            FullName = fullName.Trim();
            Email = email.Trim();
            NormalizedEmail = Email.ToUpperInvariant();
            Phone = phone.Trim();

            PasswordHash = passwordHash;

            IsActive = true;
            CreatedAt = DateTimeOffset.UtcNow;
        }

        public void UpdateProfile(string fullName, string phone)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
            ArgumentException.ThrowIfNullOrWhiteSpace(phone);

            FullName = fullName.Trim();
            Phone = phone.Trim();
        }

        public void ChangePasswordHash(string passwordHash)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

            PasswordHash = passwordHash;
        }

        public void Activate()
        {
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}

