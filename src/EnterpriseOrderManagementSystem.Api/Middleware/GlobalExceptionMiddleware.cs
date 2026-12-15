
using EnterpriseOrderManagementSystem.Application.Common.Exceptions;
using EnterpriseOrderManagementSystem.Domain.Common.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseOrderManagementSystem.Api.Middleware;

/// <summary>
/// Converts unhandled application and domain exceptions into
/// standardized RFC 9457 Problem Details HTTP responses.
/// </summary>
public sealed class GlobalExceptionMiddleware
{
    private const string ProblemContentType = "application/problem+json";

    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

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

        context.Response.Clear();

        context.Response.StatusCode = problemDetails.Status
            ?? StatusCodes.Status500InternalServerError;

        // RFC 9457 requires this media type for Problem Details responses.
        context.Response.ContentType = ProblemContentType;

        var json = System.Text.Json.JsonSerializer.Serialize(
            problemDetails,
            problemDetails.GetType(),
            new System.Text.Json.JsonSerializerOptions(
                System.Text.Json.JsonSerializerDefaults.Web));

        await context.Response.WriteAsync(
            json,
            System.Text.Encoding.UTF8,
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
            context.TraceIdentifier);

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
            context.TraceIdentifier);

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
            "Unhandled exception. TraceId: {TraceId}",
            context.TraceIdentifier);

        return CreateProblemDetails(
            context,
            StatusCodes.Status500InternalServerError,
            "Internal Server Error",
            "An unexpected error occurred. Please try again later.",
            "INTERNAL_SERVER_ERROR");
    }

    /// <summary>
    /// Adds application-specific metadata to the standard Problem Details response.
    /// </summary>
    private static void AddExtensions(
        ProblemDetails problemDetails,
        string errorCode,
        string traceId)
    {
        problemDetails.Extensions["errorCode"] = errorCode;
        problemDetails.Extensions["traceId"] = traceId;
    }
}