using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace EnterpriseOrderManagementSystem.Api.Swagger;

/// <summary>
/// Documents standardized RFC 9457 Problem Details responses
/// for API operations in Swagger/OpenAPI.
/// </summary>
public sealed class ProblemDetailsOperationFilter : IOperationFilter
{
    #region Public Methods

    /// <summary>
    /// Adds standard error responses to the OpenAPI operation.
    /// </summary>
    public void Apply(
        OpenApiOperation operation,
        OperationFilterContext context)
    {
        ArgumentNullException.ThrowIfNull(operation);
        ArgumentNullException.ThrowIfNull(context);

        // HTTP 400 - Validation errors.
        AddProblemResponse(
            operation,
            context,
            StatusCodes.Status400BadRequest,
            "Bad Request - Validation or business rule error",
            typeof(ValidationProblemDetails));

        // HTTP 404 - Resource not found.
        AddProblemResponse(
            operation,
            context,
            StatusCodes.Status404NotFound,
            "Resource Not Found",
            typeof(ProblemDetails));

        // HTTP 409 - Conflict.
        AddProblemResponse(
            operation,
            context,
            StatusCodes.Status409Conflict,
            "Conflict",
            typeof(ProblemDetails));

        // HTTP 500 - Unexpected server error.
        AddProblemResponse(
            operation,
            context,
            StatusCodes.Status500InternalServerError,
            "Internal Server Error",
            typeof(ProblemDetails));
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Adds a Problem Details response to an OpenAPI operation.
    /// </summary>
    private static void AddProblemResponse(
        OpenApiOperation operation,
        OperationFilterContext context,
        int statusCode,
        string description,
        Type responseType)
    {
        var responseKey = statusCode.ToString();

        // Do not overwrite an explicitly documented response.
        if (operation.Responses is null)
        {
            operation.Responses = new OpenApiResponses();
        }

        if (operation.Responses.ContainsKey(responseKey))
        {
            return;
        }

        // Generate the response schema.
        var schema = context.SchemaGenerator.GenerateSchema(
            responseType,
            context.SchemaRepository);

        // Initialize response content explicitly.
        var content = new Dictionary<string, OpenApiMediaType>
        {
            ["application/problem+json"] = new OpenApiMediaType
            {
                Schema = schema
            }
        };

        // Add the Problem Details response.
        operation.Responses.Add(
            responseKey,
            new OpenApiResponse
            {
                Description = description,
                Content = content
            });
    }

    #endregion
}