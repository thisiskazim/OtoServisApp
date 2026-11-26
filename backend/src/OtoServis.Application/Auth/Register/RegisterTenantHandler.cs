using OtoServis.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Application.Auth.Register
{
    public sealed class RegisterTenantHandler
    {
        private readonly IPasswordService _passwordService;
        private readonly ITenantRegistrationRepository _repository;

        public RegisterTenantHandler(
            IPasswordService passwordService,
            ITenantRegistrationRepository repository)
        {
            _passwordService = passwordService;
            _repository = repository;
        }

        public Task<RegisterTenantResult> HandleAsync(
            RegisterTenantRequest request,
            CancellationToken cancellationToken)
        {
            var tenant = new Tenant(
                request.CompanyName,
                request.Subdomain,
                request.Phone);

            var passwordHash = _passwordService.HashPassword(request.Password);

            var user = new User(
                tenant.Id,
                request.FullName,
                request.Email,
                request.Phone,
                passwordHash);

            return _repository.AddAsync(tenant, user, cancellationToken);
        }
    }
}
