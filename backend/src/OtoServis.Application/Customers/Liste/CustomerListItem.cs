using OtoServis.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Application.Customers.Liste
{
    public sealed record CustomerListItem(
        Guid Id,
        CustomerType CustomerType,
        string FullName,
        DateTimeOffset CreatedAt,
        string Phone,
        string? Email);
}
