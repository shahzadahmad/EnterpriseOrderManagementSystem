using EnterpriseOrderManagementSystem.Api.Middleware;
using EnterpriseOrderManagementSystem.API.Middleware;
using EnterpriseOrderManagementSystem.Application.DependencyInjection;
using EnterpriseOrderManagementSystem.Infrastructure.DependencyInjection;
using EnterpriseOrderManagementSystem.Infrastructure.Persistence.Seeding;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

#region Service Registration


builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // Standardize automatic model-validation failures
        // using the RFC 9457 Problem Details format.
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

            // Add the same application metadata used by global exception handling.
            problemDetails.Extensions["errorCode"] = "VALIDATION_ERROR";
            problemDetails.Extensions["traceId"] =
                actionContext.HttpContext.TraceIdentifier;

            var result = new BadRequestObjectResult(problemDetails);

            result.ContentTypes.Add("application/problem+json");

            return result;
        };
    });

// Swagger / OpenAPI services for interactive API testing.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "Enterprise Order Management System API",
        Version = "v1",
        Description = "API endpoints for the Enterprise Order Management System."
    });
});


builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

#endregion

var app = builder.Build();

#region HTTP Request Pipeline

// Enable Swagger UI in Development so endpoints can be tested interactively.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "Enterprise Order Management System API v1");

        options.RoutePrefix = "swagger";
    });

    #region Database Seeding

    using var scope = app.Services.CreateScope();

    var seeder = scope.ServiceProvider
        .GetRequiredService<DatabaseSeeder>();

    await seeder.SeedAsync();

    #endregion
}

// 1. Generate or propagate the correlation ID.
// Must execute before exception handling.
app.UseMiddleware<CorrelationIdMiddleware>();

// 2. Handle unhandled exceptions using RFC 9457 ProblemDetails.
app.UseGlobalExceptionHandling();

// 3. Redirect HTTP requests to HTTPS.
app.UseHttpsRedirection();

// 4. Authentication (register here when authentication is configured).
// app.UseAuthentication();

// 5. Authorization.
app.UseAuthorization();

// 6. Map controller endpoints.
app.MapControllers();

#endregion

app.Run();


// Allows WebApplicationFactory to bootstrap the API in integration tests.
public partial class Program
{
}