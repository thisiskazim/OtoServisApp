using OtoServis.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Application.Customers
{
        public sealed class CustomerRequest
        {
            public required string FullName { get; init; }
            public required string Phone { get; init; }
            public string? SecondaryPhone { get; init; }
            public string? Email { get; init; }
            public string? Address { get; init; }
            public CustomerType CustomerType { get; init; }
            public string? TaxOffice { get; init; }
            public string? TaxNumber { get; init; }
            public string? Notes { get; init; }

        }
}
