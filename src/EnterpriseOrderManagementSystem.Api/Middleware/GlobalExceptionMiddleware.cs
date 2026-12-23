
using EnterpriseOrderManagementSystem.Application.Common.Exceptions;
using EnterpriseOrderManagementSystem.Domain.Common.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace EnterpriseOrderManagementSystem.Api.Middleware;

/// <summary>
/// Converts unhandled application and domain exceptions into
/// standardized RFC 9457 Problem Details HTTP responses.
/// </summary>
public sealed class GlobalExceptionMiddleware
{
    #region Constants

    private const string ProblemContentType = "application/problem+json";

    private const string CorrelationIdKey = "X-Correlation-ID";

    #endregion

    #region Fields

    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    #endregion

    #region Constructor

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Executes the next middleware and handles exceptions raised downstream.
    /// </summary>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException)
            when (context.RequestAborted.IsCancellationRequested)
        {
            // The client disconnected or cancelled the request.
            // Do not attempt to write an error response to an aborted request.
        }
        catch (Exception exception)
        {
            if (context.Response.HasStarted)
            {
                _logger.LogError(
                    exception,
                    "An exception occurred after the HTTP response started. TraceId: {TraceId}",
                    context.TraceIdentifier);

                throw;
            }

            await HandleExceptionAsync(context, exception);
        }
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Maps exceptions to appropriate Problem Details responses.
    /// </summary>
    private async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        var problemDetails = exception switch
        {
            ValidationException validationException =>
                CreateValidationProblemDetails(context, validationException),

            NotFoundException =>
                CreateProblemDetails(
                    context,
                    StatusCodes.Status404NotFound,
                    "Resource Not Found",
                    exception.Message,
                    "NOT_FOUND"),

            ConflictException =>
                CreateProblemDetails(
                    context,
                    StatusCodes.Status409Conflict,
                    "Conflict",
                    exception.Message,
                    "CONFLICT"),

            BusinessRuleViolationException =>
                CreateProblemDetails(
                    context,
                    StatusCodes.Status400BadRequest,
                    "Business Rule Violation",
                    exception.Message,
                    "BUSINESS_RULE_VIOLATION"),

            DomainException =>
                CreateProblemDetails(
                    context,
                    StatusCodes.Status400BadRequest,
                    "Domain Error",
                    exception.Message,
                    "DOMAIN_ERROR"),

            ArgumentException =>
                CreateProblemDetails(
                    context,
                    StatusCodes.Status400BadRequest,
                    "Invalid Argument",
                    exception.Message,
                    "INVALID_ARGUMENT"),

            _ => CreateUnexpectedProblemDetails(context, exception)
        };

        await WriteProblemDetailsAsync(context, problemDetails);
    }

    /// <summary>
    /// Writes the Problem Details response using the RFC 9457 media type.
    /// Preserves the correlation ID response header after clearing the response.
    /// </summary>
    private static async Task WriteProblemDetailsAsync(
        HttpContext context,
        ProblemDetails problemDetails)
    {
        // Clear any previously configured response.
        context.Response.Clear();

        // Restore the correlation ID response header.
        if (context.Items.TryGetValue(
                CorrelationIdKey,
                out var correlationId)
            && correlationId is not null)
        {
            context.Response.Headers[CorrelationIdKey] =
                correlationId.ToString();
        }

        // Configure the ProblemDetails response.
        context.Response.StatusCode = problemDetails.Status
            ?? StatusCodes.Status500InternalServerError;

        context.Response.ContentType = ProblemContentType;

        var json = JsonSerializer.Serialize(
            problemDetails,
            problemDetails.GetType(),
            new JsonSerializerOptions(JsonSerializerDefaults.Web));

        await context.Response.WriteAsync(
            json,
            Encoding.UTF8,
            context.RequestAborted);
    }

    /// <summary>
    /// Creates a validation response that retains field-level error details.
    /// </summary>
    private static ValidationProblemDetails CreateValidationProblemDetails(
        HttpContext context,
        ValidationException exception)
    {
        var errors = exception.Errors
            .GroupBy(error => error.PropertyName ?? string.Empty)
            .ToDictionary(
                group => group.Key,
                group => group
                    .Select(error => error.ErrorMessage)
                    .Distinct()
                    .ToArray());

        var problemDetails = new ValidationProblemDetails(errors)
        {
            Type = "about:blank",
            Title = "One or more validation errors occurred.",
            Status = StatusCodes.Status400BadRequest,
            Detail = "See the errors property for validation details.",
            Instance = context.Request.Path.Value
        };

        AddExtensions(
            problemDetails,
            "VALIDATION_ERROR",
            context.TraceIdentifier,
            context.Items[CorrelationIdKey]?.ToString());

        return problemDetails;
    }

    /// <summary>
    /// Creates a standard Problem Details response for a known exception.
    /// </summary>
    private static ProblemDetails CreateProblemDetails(
        HttpContext context,
        int statusCode,
        string title,
        string detail,
        string errorCode)
    {
        var problemDetails = new ProblemDetails
        {
            Type = "about:blank",
            Title = title,
            Status = statusCode,
            Detail = detail,
            Instance = context.Request.Path.Value
        };

        AddExtensions(
            problemDetails,
            errorCode,
            context.TraceIdentifier,
            context.Items[CorrelationIdKey]?.ToString());

        return problemDetails;
    }

    /// <summary>
    /// Logs unexpected exceptions without exposing internal details to clients.
    /// </summary>
    private ProblemDetails CreateUnexpectedProblemDetails(
        HttpContext context,
        Exception exception)
    {
        _logger.LogError(
            exception,
            "An unexpected exception occurred while processing request {TraceId}.",
            context.TraceIdentifier);

        return CreateProblemDetails(
            context,
            StatusCodes.Status500InternalServerError,
            "Internal Server Error",
            "An unexpected error occurred. Please try again later.",
            "INTERNAL_SERVER_ERROR");
    }

    /// <summary>
    /// Adds application-specific metadata to the Problem Details response.
    /// </summary>
    private static void AddExtensions(
        ProblemDetails problemDetails,
        string errorCode,
        string traceId,
        string? correlationId = null)
    {
        problemDetails.Extensions["errorCode"] = errorCode;
        problemDetails.Extensions["traceId"] = traceId;

        if (!string.IsNullOrWhiteSpace(correlationId))
        {
            problemDetails.Extensions["correlationId"] = correlationId;
        }
    }

    #endregion
}
