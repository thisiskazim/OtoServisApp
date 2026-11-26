using OtoServis.Api.Errors;
using OtoServis.Application.Auth.Register;

namespace OtoServis.Api.Endpoints.Auth;

internal static class RegisterTenantEndpoint
{
    internal static async Task<IResult> HandleAsync(
        RegisterTenantRequest request,
        RegisterTenantHandler handler,
        CancellationToken cancellationToken)
    {
        var errors = RegisterTenantRequestValidator.Validate(request);
        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors, title: "Kayıt bilgilerini kontrol edin.");
        }

        var result = await handler.HandleAsync(request, cancellationToken);
        return result switch
        {
            RegisterTenantResult.Created => Results.StatusCode(StatusCodes.Status201Created),
            RegisterTenantResult.EmailAlreadyInUse => ApiProblems.Conflict("email", "E-posta adresi zaten kullanımda."),
            RegisterTenantResult.SubdomainAlreadyInUse => ApiProblems.Conflict("subdomain", "Alt alan adı zaten kullanımda."),
            _ => throw new InvalidOperationException($"Bilinmeyen kayıt sonucu: {result}")
        };
    }
}
