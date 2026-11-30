using Microsoft.IdentityModel.Tokens;
using OtoServis.Application.Auth.Login;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;


namespace OtoServis.Api.Auth
{
    public sealed class JwtAccessTokens(SigningCredentials credentials)
    {
        public const string Issuer = "OtoServis.Auth";
        public const string Audience = "OtoServis.Api";
        internal const string TenantClaim = "tenant_id";
        private const int LifetimeSeconds = 30 * 60;

        public LoginResponse Create(Guid userId, Guid tenantId)
        {
            var now = DateTime.UtcNow;

            var token = new JwtSecurityToken(
                issuer: Issuer,
                audience: Audience,
                claims:
                [
                    new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
                    new Claim(TenantClaim, tenantId.ToString()),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                ],
                notBefore: now,
                expires: now.AddSeconds(LifetimeSeconds),
                signingCredentials: credentials);

            return new LoginResponse
            {
                AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiresIn = LifetimeSeconds
            };
        }
    }
}
