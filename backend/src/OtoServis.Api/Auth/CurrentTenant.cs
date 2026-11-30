using System.Security.Claims;
using OtoServis.Application.Auth;

namespace OtoServis.Api.Auth;

internal sealed class CurrentTenant(IHttpContextAccessor accessor) : ICurrentTenant
{
    public Guid? TenantId => ReadTenantId(accessor.HttpContext?.User);

    internal static Guid? ReadTenantId(ClaimsPrincipal? user)
    {
        if (user?.Identity?.IsAuthenticated != true)
            return null;

        var value = user.FindFirst(JwtAccessTokens.TenantClaim)?.Value;
        return Guid.TryParse(value, out var id) && id != Guid.Empty ? id : null;
    }
}
