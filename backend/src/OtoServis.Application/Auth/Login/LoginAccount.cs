using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Application.Auth.Login
{
    //Giriş kontrolü için User ve Tenant tablolarından okunan bilgileri taşır.
    public sealed record LoginAccount(
        Guid UserId,
        Guid TenantId,
        string PasswordHash,
        bool UserIsActive,
        bool TenantIsActive);

}
