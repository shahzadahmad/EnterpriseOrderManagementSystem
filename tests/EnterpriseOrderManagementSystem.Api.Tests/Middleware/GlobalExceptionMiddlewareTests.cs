
using System.Text.Json;
using EnterpriseOrderManagementSystem.Api.Middleware;
using EnterpriseOrderManagementSystem.Application.Common.Exceptions;
using EnterpriseOrderManagementSystem.Domain.Common.Exceptions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace EnterpriseOrderManagementSystem.Api.Tests.Middleware;

/// <summary>
/// Tests the global exception middleware and its RFC 9457 responses.
/// </summary>
public sealed class GlobalExceptionMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_WhenValidationFails_ReturnsValidationProblemDetails()
    {
        // Arrange
        var exception = new ValidationException(
        [
            new ValidationFailure("Email", "Email is required."),
            new ValidationFailure("Email", "Email must be valid."),
            new ValidationFailure("FirstName", "First name is required.")
        ]);

        // Act
        var result = await InvokeMiddlewareAsync(exception);

        using var json = result.Json;
        var root = json.RootElement;

        // Assert
        Assert.Equal(StatusCodes.Status400BadRequest, result.Context.Response.StatusCode);
        Assert.StartsWith(
            "application/problem+json",
            result.Context.Response.ContentType);

        Assert.Equal(
            "One or more validation errors occurred.",
            root.GetProperty("title").GetString());

        Assert.Equal(
            "VALIDATION_ERROR",
            root.GetProperty("errorCode").GetString());

        Assert.Equal(
            "/api/test",
            root.GetProperty("instance").GetString());

        var errors = root.GetProperty("errors");

        Assert.Equal(
            2,
            errors.GetProperty("Email").GetArrayLength());

        Assert.Equal(
            "First name is required.",
            errors.GetProperty("FirstName")[0].GetString());

        Assert.True(root.TryGetProperty("traceId", out _));
    }

    [Fact]
    public async Task InvokeAsync_WhenResourceIsNotFound_Returns404ProblemDetails()
    {
        // Arrange
        var exception = new NotFoundException(
            "Customer",
            Guid.NewGuid());

        // Act
        var result = await InvokeMiddlewareAsync(exception);

        using var json = result.Json;
        var root = json.RootElement;

        // Assert
        Assert.Equal(StatusCodes.Status404NotFound, result.Context.Response.StatusCode);
        Assert.Equal("Resource Not Found", root.GetProperty("title").GetString());
        Assert.Equal("NOT_FOUND", root.GetProperty("errorCode").GetString());
        Assert.True(root.TryGetProperty("detail", out _));
        Assert.True(root.TryGetProperty("traceId", out _));
    }


    [Fact]
    public async Task InvokeAsync_WhenConflictOccurs_Returns409ProblemDetails()
    {
        // Arrange
        var exception = new ConflictException(
            "A payment already exists for this order.");

        // Act
        var result = await InvokeMiddlewareAsync(exception);

        using var json = result.Json;
        var root = json.RootElement;

        // Assert
        Assert.Equal(
            StatusCodes.Status409Conflict,
            result.Context.Response.StatusCode);

        Assert.Equal(
            "application/problem+json",
            result.Context.Response.ContentType);

        Assert.Equal(
            "Conflict",
            root.GetProperty("title").GetString());

        Assert.Equal(
            StatusCodes.Status409Conflict,
            root.GetProperty("status").GetInt32());

        Assert.Equal(
            "A payment already exists for this order.",
            root.GetProperty("detail").GetString());

        Assert.Equal(
            "CONFLICT",
            root.GetProperty("errorCode").GetString());

        Assert.True(root.TryGetProperty("traceId", out _));
    }

    [Fact]
    public async Task InvokeAsync_WhenBusinessRuleIsViolated_Returns400ProblemDetails()
    {
        // Arrange
        var exception = new BusinessRuleViolationException(
            "An order cannot be shipped before confirmation.");

        // Act
        var result = await InvokeMiddlewareAsync(exception);

        using var json = result.Json;
        var root = json.RootElement;

        // Assert
        Assert.Equal(
            StatusCodes.Status400BadRequest,
            result.Context.Response.StatusCode);

        Assert.Equal(
            "application/problem+json",
            result.Context.Response.ContentType);

        Assert.Equal(
            "Business Rule Violation",
            root.GetProperty("title").GetString());

        Assert.Equal(
            StatusCodes.Status400BadRequest,
            root.GetProperty("status").GetInt32());

        Assert.Equal(
            "An order cannot be shipped before confirmation.",
            root.GetProperty("detail").GetString());

        Assert.Equal(
            "BUSINESS_RULE_VIOLATION",
            root.GetProperty("errorCode").GetString());

        Assert.True(root.TryGetProperty("traceId", out _));
    }

    [Fact]
    public async Task InvokeAsync_WhenUnexpectedExceptionOccurs_ReturnsGeneric500Response()
    {
        // Arrange
        var exception = new InvalidOperationException(
            "Sensitive internal implementation detail.");

        // Act
        var result = await InvokeMiddlewareAsync(exception);

        using var json = result.Json;
        var root = json.RootElement;

        // Assert
        Assert.Equal(
            StatusCodes.Status500InternalServerError,
            result.Context.Response.StatusCode);

        Assert.Equal(
            "INTERNAL_SERVER_ERROR",
            root.GetProperty("errorCode").GetString());

        Assert.Equal(
            "An unexpected error occurred. Please try again later.",
            root.GetProperty("detail").GetString());

        Assert.DoesNotContain(
            "Sensitive internal implementation detail.",
            root.ToString());
    }

    [Fact]
    public async Task InvokeAsync_WhenUnexpectedExceptionOccurs_ReturnsGenericProblemDetails()
    {
        // Arrange
        var exception = new Exception(
            "Sensitive database connection information.");

        var (context, json) = await InvokeMiddlewareAsync(exception);

        using (json)
        {
            // Assert
            Assert.Equal(
                StatusCodes.Status500InternalServerError,
                context.Response.StatusCode);

            Assert.Equal(
                "application/problem+json",
                context.Response.ContentType);

            Assert.Equal(
                "Internal Server Error",
                json.RootElement.GetProperty("title").GetString());

            Assert.Equal(
                500,
                json.RootElement.GetProperty("status").GetInt32());

            Assert.Equal(
                "An unexpected error occurred. Please try again later.",
                json.RootElement.GetProperty("detail").GetString());

            Assert.Equal(
                "INTERNAL_SERVER_ERROR",
                json.RootElement.GetProperty("errorCode").GetString());

            Assert.Equal(
                context.TraceIdentifier,
                json.RootElement.GetProperty("traceId").GetString());

            Assert.DoesNotContain(
                "Sensitive database connection information.",
                json.RootElement.GetRawText());
        }
    }

    private static async Task<(
        DefaultHttpContext Context,
        JsonDocument Json)> InvokeMiddlewareAsync(
            Exception exception)
    {
        var context = new DefaultHttpContext();

        context.Request.Path = "/api/test";
        context.Response.Body = new MemoryStream();

        var middleware = new GlobalExceptionMiddleware(
            _ => Task.FromException(exception),
            NullLogger<GlobalExceptionMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        context.Response.Body.Position = 0;

        var json = await JsonDocument.ParseAsync(
            context.Response.Body);

        return (context, json);
    }
}
