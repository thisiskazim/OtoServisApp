using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using OtoServis.Domain.Enums;
using OtoServis.Infrastructure;
using System.Threading.RateLimiting;
using OtoServis.Application.Auth;
using OtoServis.Infrastructure.Auth;
using OtoServis.Application.Auth.Register;
using OtoServis.Infrastructure.Auth.Register;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using OtoServis.Api.Auth;
using OtoServis.Application.Auth.Login;
using OtoServis.Infrastructure.Auth.Login;
using OtoServis.Application.Customers;
using OtoServis.Infrastructure.Customers;
using OtoServis.Application.Vehicles;
using OtoServis.Infrastructure.Vehicles;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<OtoServisDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter<CustomerType>()));
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentTenant, CurrentTenant>();
builder.Services.AddScoped<IPasswordService, PasswordService>();
builder.Services.AddScoped<ITenantRegistrationRepository, TenantRegistrationRepository>();
builder.Services.AddScoped<RegisterTenantHandler>();
builder.Services.AddScoped<ILoginRepository, LoginRepository>();
builder.Services.AddScoped<LoginHandler>();

builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<CustomersHandler>();
builder.Services.AddScoped<IVehicleRepository, VehicleRepository>();
builder.Services.AddScoped<VehicleHandler>();

var encodedKey = builder.Configuration["Jwt:SigningKey"]
    ?? throw new InvalidOperationException("Jwt:SigningKey tanımlanmalı.");

var keyBytes = Convert.FromBase64String(encodedKey);

if (keyBytes.Length < 32)
    throw new InvalidOperationException("JWT anahtarı en az 32 bayt olmalı.");

var signingKey = new SymmetricSecurityKey(keyBytes);

builder.Services.AddSingleton(new JwtAccessTokens(
    new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256)));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = context =>
            {
                if (CurrentTenant.ReadTenantId(context.Principal) is null)
                    context.Fail("Token geçerli bir servis kimliği içermiyor.");

                return Task.CompletedTask;
            }
        };
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = JwtAccessTokens.Issuer,
            ValidateAudience = true,
            ValidAudience = JwtAccessTokens.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();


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

if (app.Environment.IsDevelopment() &&
    app.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"))
{
    using var scope = app.Services.CreateScope();

    var dbContext = scope.ServiceProvider
        .GetRequiredService<OtoServisDbContext>();

    await dbContext.Database.MigrateAsync();
}

app.UseExceptionHandler();
app.UseCors("Frontend");
app.UseRateLimiter();
app.MapHealthChecks("/health");
app.MapControllers();
app.UseAuthentication();
app.UseAuthorization();
app.Run();

// Allows WebApplicationFactory-based integration tests to reference the entry point.
public partial class Program;
