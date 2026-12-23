
using EnterpriseOrderManagementSystem.Api.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace EnterpriseOrderManagementSystem.Api.Tests.Middleware;

/// <summary>
/// Unit tests for CorrelationIdMiddleware.
/// </summary>
public sealed class CorrelationIdMiddlewareTests
{
    #region Constants

    private const string CorrelationIdHeader = "X-Correlation-ID";

    #endregion

    #region Tests

    [Fact]
    public async Task InvokeAsync_WithIncomingCorrelationId_ReturnsSameId()
    {
        // Arrange
        const string expectedId = "test-correlation-123";

        var context = new DefaultHttpContext();

        context.Request.Headers[CorrelationIdHeader] = expectedId;

        var middleware = CreateMiddleware();

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        Assert.Equal(
            expectedId,
            context.Response.Headers[CorrelationIdHeader].ToString());

        Assert.Equal(
            expectedId,
            context.Items[CorrelationIdHeader]?.ToString());
    }

    [Fact]
    public async Task InvokeAsync_WithoutIncomingCorrelationId_GeneratesNewId()
    {
        // Arrange
        var context = new DefaultHttpContext();

        var middleware = CreateMiddleware();

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        var correlationId =
            context.Response.Headers[CorrelationIdHeader].ToString();

        Assert.False(string.IsNullOrWhiteSpace(correlationId));

        Assert.True(Guid.TryParseExact(correlationId, "N", out _));

        Assert.Equal(
            correlationId,
            context.Items[CorrelationIdHeader]?.ToString());
    }

    [Fact]
    public async Task InvokeAsync_WithInvalidCorrelationId_GeneratesNewId()
    {
        // Arrange
        const string invalidId = "invalid correlation id with spaces";

        var context = new DefaultHttpContext();

        context.Request.Headers[CorrelationIdHeader] = invalidId;

        var middleware = CreateMiddleware();

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        var correlationId =
            context.Response.Headers[CorrelationIdHeader].ToString();

        Assert.NotEqual(invalidId, correlationId);

        Assert.True(Guid.TryParseExact(correlationId, "N", out _));
    }

    [Fact]
    public async Task InvokeAsync_WithExcessivelyLongCorrelationId_GeneratesNewId()
    {
        // Arrange
        var invalidId = new string('a', 129);

        var context = new DefaultHttpContext();

        context.Request.Headers[CorrelationIdHeader] = invalidId;

        var middleware = CreateMiddleware();

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        var correlationId =
            context.Response.Headers[CorrelationIdHeader].ToString();

        Assert.NotEqual(invalidId, correlationId);

        Assert.True(Guid.TryParseExact(correlationId, "N", out _));
    }

    [Fact]
    public async Task InvokeAsync_AlwaysCallsNextMiddleware()
    {
        // Arrange
        var context = new DefaultHttpContext();

        var nextMiddlewareCalled = false;

        var middleware = new CorrelationIdMiddleware(
            _ =>
            {
                nextMiddlewareCalled = true;
                return Task.CompletedTask;
            },
            NullLogger<CorrelationIdMiddleware>.Instance);

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        Assert.True(nextMiddlewareCalled);
    }

    [Fact]
    public async Task InvokeAsync_WithIncomingCorrelationId_SetsResponseHeader()
    {
        // Arrange
        const string expectedId = "correlation-test-456";

        var context = new DefaultHttpContext();

        context.Request.Headers[CorrelationIdHeader] = expectedId;

        var middleware = CreateMiddleware();

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        Assert.True(
            context.Response.Headers.ContainsKey(CorrelationIdHeader));

        Assert.Equal(
            expectedId,
            context.Response.Headers[CorrelationIdHeader].ToString());
    }

    [Fact]
    public async Task InvokeAsync_WithIncomingCorrelationId_StoresIdInHttpContextItems()
    {
        // Arrange
        const string expectedId = "correlation-test-789";

        var context = new DefaultHttpContext();

        context.Request.Headers[CorrelationIdHeader] = expectedId;

        var middleware = CreateMiddleware();

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        Assert.True(context.Items.ContainsKey(CorrelationIdHeader));

        Assert.Equal(
            expectedId,
            context.Items[CorrelationIdHeader]?.ToString());
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Creates a middleware instance for unit testing.
    /// </summary>
    private static CorrelationIdMiddleware CreateMiddleware()
    {
        return new CorrelationIdMiddleware(
            _ => Task.CompletedTask,
            NullLogger<CorrelationIdMiddleware>.Instance);
    }

    #endregion
}