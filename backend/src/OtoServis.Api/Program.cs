using Microsoft.EntityFrameworkCore;
using OtoServis.Infrastructure;
using System.Threading.RateLimiting;
using OtoServis.Application.Auth;
using OtoServis.Infrastructure.Auth;
using OtoServis.Application.Auth.Register;
using OtoServis.Infrastructure.Auth.Register;
using OtoServis.Api.Endpoints.Auth;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<OtoServisDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddScoped<IPasswordService, PasswordService>();
builder.Services.AddScoped<ITenantRegistrationRepository, TenantRegistrationRepository>();
builder.Services.AddScoped<RegisterTenantHandler>();

builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
        context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
});
builder.Services.AddHealthChecks();
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod();
    });
});
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 100,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseCors("Frontend");
app.UseRateLimiter();
app.MapHealthChecks("/health");
app.MapAuthEndpoints();
app.Run();

// Allows WebApplicationFactory-based integration tests to reference the entry point.
public partial class Program;
