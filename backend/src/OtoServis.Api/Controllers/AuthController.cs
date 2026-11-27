using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OtoServis.Api.Errors;
using OtoServis.Application.Auth.Register;
using System.ComponentModel.DataAnnotations;
using OtoServis.Application.Auth.Login;

namespace OtoServis.Api.Controllers
{
    [ApiController]
    [Route("api/v1/auth")]
    public sealed class AuthController : ControllerBase
    {
        private readonly RegisterTenantHandler _registerHandler;

        public AuthController(RegisterTenantHandler registerHandler)
        {
            _registerHandler = registerHandler;
        }

        [AllowAnonymous]
        [HttpPost("register", Name = "registerTenant")]
        public async Task<IResult> Register(
            [FromBody] RegisterTenantRequest request,
            CancellationToken cancellationToken)
        {
            var errors = RegisterTenantRequestValidator.Validate(request);

            if (errors.Count > 0)
            {
                return Results.ValidationProblem(
                    errors,
                    title: "Kayıt bilgilerini kontrol edin.");
            }

            var result = await _registerHandler.HandleAsync(request, cancellationToken);

            return result switch
            {
                RegisterTenantResult.Created =>
                    Results.StatusCode(StatusCodes.Status201Created),

                RegisterTenantResult.EmailAlreadyInUse =>
                    ApiProblems.Conflict("email", "E-posta adresi zaten kullanımda."),

                RegisterTenantResult.SubdomainAlreadyInUse =>
                    ApiProblems.Conflict("subdomain", "Alt alan adı zaten kullanımda."),

                _ => throw new InvalidOperationException($"Bilinmeyen kayıt sonucu: {result}")
            };
        }


        [AllowAnonymous]
        [HttpPost("login", Name = "login")]
        public async Task<IResult> Login(
        [FromBody] LoginRequest request,
        [FromServices] LoginHandler loginHandler,
        [FromServices] JwtAccessTokens tokens,
        CancellationToken cancellationToken)
        {
            var errors = new Dictionary<string, string[]>();

            if (string.IsNullOrWhiteSpace(request.Email) ||
                !new EmailAddressAttribute().IsValid(request.Email.Trim()))
            {
                errors["email"] = ["Geçerli bir e-posta adresi girin."];
            }

            if (string.IsNullOrWhiteSpace(request.Password))
                errors["password"] = ["Parola zorunludur."];

            if (errors.Count > 0)
                return Results.ValidationProblem(errors, title: "Giriş bilgilerini kontrol edin.");

            var account = await loginHandler.HandleAsync(request, cancellationToken);

            if (account is null)
            {
                Response.Headers.WWWAuthenticate = "Bearer";

                return Results.Problem(
                    statusCode: StatusCodes.Status401Unauthorized,
                    title: "Giriş yapılamadı.",
                    detail: "E-posta adresinizi ve parolanızı kontrol edin.");
            }

            Response.Headers.CacheControl = "no-store";
            return Results.Ok(tokens.Create(account.UserId, account.TenantId));
        }

    }





}
