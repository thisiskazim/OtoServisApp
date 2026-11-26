using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Application.Auth.Register
{
    public sealed class RegisterTenantRequest
    {
        public required string CompanyName { get; init; }
        public required string Subdomain { get; init; }
        public required string Phone { get; init; }

        public required string FullName { get; init; }
        public required string Email { get; init; }
        public required string Password { get; init; }
    }
}
