using EnterpriseOrderManagementSystem.Application.Common.Exceptions;
using EnterpriseOrderManagementSystem.Application.Features.Customers.Commands;
using EnterpriseOrderManagementSystem.Application.Features.Customers.Queries;
using EnterpriseOrderManagementSystem.Domain.Common.Exceptions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc.Testing;
using Moq;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace EnterpriseOrderManagementSystem.Api.Tests.Integration;

/// <summary>
/// Integration tests for standardized RFC 9457 ProblemDetails responses.
/// </summary>
public sealed class ProblemDetailsIntegrationTests
    : IClassFixture<ApiTestFactory>
{
    #region Constants

    private const string CorrelationIdHeader = "X-Correlation-ID";

    private const string ProblemContentType = "application/problem+json";

    #endregion

    #region Fields

    private readonly ApiTestFactory _factory;
    private readonly HttpClient _client;

    #endregion

    #region Constructor

    public ProblemDetailsIntegrationTests(ApiTestFactory factory)
    {
        _factory = factory;

        _factory.SenderMock.Reset();

        _client = _factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });
    }

    #endregion

    #region Validation Tests

    [Fact]
    public async Task CreateCustomer_WithInvalidModel_ReturnsValidationProblemDetails()
    {
        // Arrange
        var request = new
        {
            FirstName = "Ali",
            LastName = "Khan",
            Email = "invalid-email",
            PhoneCountryCode = "+92",
            PhoneNationalNumber = "3001234567",
            Street = "Main Street",
            City = "Islamabad",
            State = "ICT",
            Country = "Pakistan",
            PostalCode = "44000"
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/Customers",
            request);

        using var json = await ReadProblemDetailsAsync(response);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        AssertProblemContentType(response);

        Assert.Equal(
            "VALIDATION_ERROR",
            json.RootElement.GetProperty("errorCode").GetString());

        Assert.Equal(
            400,
            json.RootElement.GetProperty("status").GetInt32());

        Assert.True(
            json.RootElement.TryGetProperty("errors", out _));

        Assert.True(
            json.RootElement.TryGetProperty("traceId", out _));

        _factory.SenderMock.Verify(
            sender => sender.Send(
                It.IsAny<CreateCustomerCommand>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateCustomer_WhenFluentValidationFails_ReturnsValidationProblemDetails()
    {
        // Arrange
        var validationException = new ValidationException(
            new[]
            {
                new ValidationFailure(
                    "Email",
                    "Email address is invalid.")
            });

        _factory.SenderMock
            .Setup(sender => sender.Send(
                It.IsAny<CreateCustomerCommand>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(validationException);

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/Customers",
            ValidCustomerRequest());

        using var json = await ReadProblemDetailsAsync(response);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        AssertProblemContentType(response);

        Assert.Equal(
            "VALIDATION_ERROR",
            json.RootElement.GetProperty("errorCode").GetString());

        Assert.True(
            json.RootElement.GetProperty("errors")
                .TryGetProperty("Email", out _));
    }

    #endregion

    #region Not Found Tests

    [Fact]
    public async Task GetCustomer_WhenNotFoundExceptionOccurs_Returns404ProblemDetails()
    {
        // Arrange
        var customerId = Guid.NewGuid();

        _factory.SenderMock
            .Setup(sender => sender.Send(
                It.IsAny<GetCustomerByIdQuery>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(
                new NotFoundException("Customer", customerId));

        // Act
        var response = await _client.GetAsync(
            $"/api/Customers/{customerId}");

        using var json = await ReadProblemDetailsAsync(response);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        AssertProblemContentType(response);

        Assert.Equal(
            "NOT_FOUND",
            json.RootElement.GetProperty("errorCode").GetString());

        Assert.Equal(
            404,
            json.RootElement.GetProperty("status").GetInt32());

        Assert.True(
            json.RootElement.TryGetProperty("traceId", out _));
    }

    #endregion

    #region Conflict Tests

    [Fact]
    public async Task CreateCustomer_WhenConflictOccurs_Returns409ProblemDetails()
    {
        // Arrange
        _factory.SenderMock
            .Setup(sender => sender.Send(
                It.IsAny<CreateCustomerCommand>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(
                new ConflictException(
                    "A customer with this email already exists."));

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/Customers",
            ValidCustomerRequest());

        using var json = await ReadProblemDetailsAsync(response);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

        AssertProblemContentType(response);

        Assert.Equal(
            "CONFLICT",
            json.RootElement.GetProperty("errorCode").GetString());

        Assert.Equal(
            409,
            json.RootElement.GetProperty("status").GetInt32());
    }

    #endregion

    #region Business Rule Tests

    [Fact]
    public async Task CreateCustomer_WhenBusinessRuleViolationOccurs_Returns400ProblemDetails()
    {
        // Arrange
        _factory.SenderMock
            .Setup(sender => sender.Send(
                It.IsAny<CreateCustomerCommand>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(
                new BusinessRuleViolationException(
                    "Customer creation violates a business rule."));

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/Customers",
            ValidCustomerRequest());

        using var json = await ReadProblemDetailsAsync(response);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        AssertProblemContentType(response);

        Assert.Equal(
            "BUSINESS_RULE_VIOLATION",
            json.RootElement.GetProperty("errorCode").GetString());

        Assert.Equal(
            400,
            json.RootElement.GetProperty("status").GetInt32());
    }

    #endregion


    #region Unexpected Exception Tests

    [Fact]
    public async Task CreateCustomer_WhenUnexpectedExceptionOccurs_ReturnsSafe500ProblemDetails()
    {
        // Arrange
        const string correlationId = "integration-test-123";

        const string sensitiveMessage =
            "Sensitive database connection information.";

        _factory.SenderMock
            .Setup(sender => sender.Send(
                It.IsAny<CreateCustomerCommand>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception(sensitiveMessage));

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "/api/Customers")
        {
            Content = JsonContent.Create(ValidCustomerRequest())
        };

        request.Headers.Add(
            CorrelationIdHeader,
            correlationId);

        // Act
        using var response = await _client.SendAsync(request);

        var responseContent =
            await response.Content.ReadAsStringAsync();

        using var json = JsonDocument.Parse(responseContent);

        // Assert: HTTP response
        Assert.Equal(
            HttpStatusCode.InternalServerError,
            response.StatusCode);

        AssertProblemContentType(response);

        // Assert: ProblemDetails properties
        var root = json.RootElement;

        Assert.Equal(
            "Internal Server Error",
            root.GetProperty("title").GetString());

        Assert.Equal(
            500,
            root.GetProperty("status").GetInt32());

        Assert.Equal(
            "An unexpected error occurred. Please try again later.",
            root.GetProperty("detail").GetString());

        Assert.Equal(
            "INTERNAL_SERVER_ERROR",
            root.GetProperty("errorCode").GetString());

        // Assert: Trace ID
        Assert.False(
            string.IsNullOrWhiteSpace(
                root.GetProperty("traceId").GetString()));

        // Assert: Correlation ID
        Assert.Equal(
            correlationId,
            root.GetProperty("correlationId").GetString());

        // Assert: Sensitive exception details are not exposed.
        Assert.DoesNotContain(
            sensitiveMessage,
            responseContent);

        // Assert: Correlation ID response header.
        Assert.True(
            response.Headers.TryGetValues(
                CorrelationIdHeader,
                out var correlationIds));

        Assert.Equal(
            correlationId,
            correlationIds!.Single());
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Provides a valid customer creation request.
    /// </summary>
    private static object ValidCustomerRequest()
    {
        return new
        {
            FirstName = "Ali",
            LastName = "Khan",
            Email = "ali.khan@example.com",
            PhoneCountryCode = "+92",
            PhoneNationalNumber = "3001234567",
            Street = "Main Street",
            City = "Islamabad",
            State = "ICT",
            Country = "Pakistan",
            PostalCode = "44000"
        };
    }

    /// <summary>
    /// Reads the RFC 9457 response body.
    /// </summary>
    private static async Task<JsonDocument> ReadProblemDetailsAsync(
        HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();

        return JsonDocument.Parse(content);
    }

    /// <summary>
    /// Verifies the RFC 9457 media type.
    /// </summary>
    private static void AssertProblemContentType(
        HttpResponseMessage response)
    {
        Assert.Equal(
            "application/problem+json",
            response.Content.Headers.ContentType?.MediaType);
    }

    #endregion

}
