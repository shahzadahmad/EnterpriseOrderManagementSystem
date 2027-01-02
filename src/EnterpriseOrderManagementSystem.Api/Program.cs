
using EnterpriseOrderManagementSystem.Api.Middleware;
using EnterpriseOrderManagementSystem.Api.Swagger;
using EnterpriseOrderManagementSystem.Application.DependencyInjection;
using EnterpriseOrderManagementSystem.Infrastructure.DependencyInjection;
using EnterpriseOrderManagementSystem.Infrastructure.Identity.Configuration;
using EnterpriseOrderManagementSystem.Infrastructure.Persistence.Seeding;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

#region Service Registration

// Register controllers and standardize automatic model-validation failures.
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = actionContext =>
        {
            var errors = actionContext.ModelState
                .Where(entry => entry.Value?.Errors.Count > 0)
                .ToDictionary(
                    entry => entry.Key,
                    entry => entry.Value!.Errors
                        .Select(error =>
                            string.IsNullOrWhiteSpace(error.ErrorMessage)
                                ? "The supplied value is invalid."
                                : error.ErrorMessage)
                        .Distinct()
                        .ToArray());

            var problemDetails = new ValidationProblemDetails(errors)
            {
                Type = "about:blank",
                Title = "One or more validation errors occurred.",
                Status = StatusCodes.Status400BadRequest,
                Detail = "See the errors property for validation details.",
                Instance = actionContext.HttpContext.Request.Path
            };

            // Add application-specific metadata.
            problemDetails.Extensions["errorCode"] = "VALIDATION_ERROR";
            problemDetails.Extensions["traceId"] =
                actionContext.HttpContext.TraceIdentifier;

            // Include correlation ID when available.
            if (actionContext.HttpContext.Items.TryGetValue(
                    "X-Correlation-ID",
                    out var correlationId))
            {
                problemDetails.Extensions["correlationId"] =
                    correlationId?.ToString();
            }

            var result = new BadRequestObjectResult(problemDetails);

            result.ContentTypes.Add("application/problem+json");

            return result;
        };
    });

// Register Swagger / OpenAPI services.
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "Enterprise Order Management System API",
        Version = "v1",
        Description = "API endpoints for the Enterprise Order Management System."
    });

    // Document standardized RFC 9457 ProblemDetails responses.
    options.OperationFilter<ProblemDetailsOperationFilter>();
});

// Register Application and Infrastructure services.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

#endregion

#region Authentication and Authorization

// Register JWT Bearer authentication.
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

// Configure JWT Bearer options using validated JwtOptions.
builder.Services
    .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>>((options, jwtOptionsAccessor) =>
    {
        var jwtOptions = jwtOptionsAccessor.Value;

        // Validate JWT secret configuration.
        if (string.IsNullOrWhiteSpace(jwtOptions.SecretKey))
        {
            throw new InvalidOperationException(
                "JWT secret key is not configured.");
        }

        byte[] secretKey;

        try
        {
            secretKey = Convert.FromBase64String(jwtOptions.SecretKey);
        }
        catch (FormatException exception)
        {
            throw new InvalidOperationException(
                "JWT secret key must be a valid Base64 value.",
                exception);
        }

        if (secretKey.Length < 32)
        {
            throw new InvalidOperationException(
                "JWT secret key must contain at least 32 bytes.");
        }

        var signingKey = new SymmetricSecurityKey(secretKey);

        options.MapInboundClaims = true;
        options.SaveToken = false;
        options.IncludeErrorDetails = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            // Validate token issuer.
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,

            // Validate token audience.
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,

            // Validate token signature.
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,

            // Validate token lifetime.
            ValidateLifetime = true,
            RequireExpirationTime = true,

            // Allow a small clock difference between systems.
            ClockSkew = TimeSpan.FromSeconds(30),

            // Map JWT claims to ASP.NET Core identity claims.
            NameClaimType = ClaimTypes.NameIdentifier,
            RoleClaimType = ClaimTypes.Role,

            // Only allow the configured HMAC SHA-256 algorithm.
            ValidAlgorithms =
            [
                SecurityAlgorithms.HmacSha256
            ]
        };
    });

// Register authorization services.
builder.Services.AddAuthorization();

#endregion

var app = builder.Build();

#region Database Seeding

// Seed initial data only in Development.
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var seeder = scope.ServiceProvider
        .GetRequiredService<DatabaseSeeder>();

    await seeder.SeedAsync();
}

#endregion

#region HTTP Request Middleware Pipeline

// 1. Generate or propagate the correlation ID.
app.UseMiddleware<CorrelationIdMiddleware>();

// 2. Handle unhandled exceptions using RFC 9457 ProblemDetails.
app.UseGlobalExceptionHandling();

// 3. Redirect HTTP requests to HTTPS.
app.UseHttpsRedirection();

// 4. Authenticate incoming requests using JWT Bearer tokens.
app.UseAuthentication();

// 5. Authorize authenticated requests.
app.UseAuthorization();

// 6. Map controller endpoints.
app.MapControllers();

#endregion

app.Run();

/// <summary>
/// Allows WebApplicationFactory to bootstrap the API in integration tests.
/// </summary>
public partial class Program
{
}
