using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Domain.Entities
{
    public sealed class Tenant: BaseEntity
    {
        public string CompanyName { get; private set; } = string.Empty;
        public string Subdomain { get; private set; } = string.Empty;
        public string Phone { get; private set; } = string.Empty;

        public string? LogoUrl { get; private set; }
        public string? Address { get; private set; }
        public string? TaxOffice { get; private set; }
        public string? TaxNumber { get; private set; }

        public string WorkOrderPrefix { get; private set; } = "IS";
        public int NextWorkOrderSeq { get; private set; } = 1;
        public decimal DefaultVatRate { get; private set; } = 20m;

        public string WhatsAppSettingsJson { get; private set; } = "{}";

        public DateTimeOffset SubscriptionEndDate { get; private set; }


        private Tenant()
        {
        }

        public Tenant(string companyName, string subdomain, string phone)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(companyName);
            ArgumentException.ThrowIfNullOrWhiteSpace(subdomain);
            ArgumentException.ThrowIfNullOrWhiteSpace(phone);

            CompanyName = companyName.Trim();
            Subdomain = subdomain.Trim().ToLowerInvariant();
            Phone = phone.Trim();

            SubscriptionEndDate = CreatedAt.AddDays(30);

        }

        public void UpdateCompanyInformation(
            string companyName,
            string phone,
            string? address,
            string? taxOffice,
            string? taxNumber)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(companyName);
            ArgumentException.ThrowIfNullOrWhiteSpace(phone);

            CompanyName = companyName.Trim();
            Phone = phone.Trim();
            Address = address?.Trim();
            TaxOffice = taxOffice?.Trim();
            TaxNumber = taxNumber?.Trim();

            MarkUpdated();
        }

        public bool HasWriteAccessAt(DateTimeOffset utcNow)
        {
            return IsActive && utcNow < SubscriptionEndDate;
        }

   
    }
}
