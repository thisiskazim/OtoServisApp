namespace OtoServis.Api.Endpoints.Auth;

internal static class AuthEndpoints
{
    internal static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var auth = app.MapGroup("/api/v1/auth");
        auth.MapPost("/register", RegisterTenantEndpoint.HandleAsync)
            .WithName("registerTenant")
            .AllowAnonymous();
    }
}
