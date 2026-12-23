
namespace EnterpriseOrderManagementSystem.Api.Middleware;

/// <summary>
/// Adds a correlation ID to each HTTP request for request tracking.
/// </summary>
public sealed class CorrelationIdMiddleware
{
    #region Constants

    private const string CorrelationIdHeader = "X-Correlation-ID";
    private const int MaximumCorrelationIdLength = 128;

    #endregion

    #region Fields

    private readonly RequestDelegate _next;
    private readonly ILogger<CorrelationIdMiddleware> _logger;

    #endregion

    #region Constructor

    public CorrelationIdMiddleware(
        RequestDelegate next,
        ILogger<CorrelationIdMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Adds correlation information to the current request.
    /// </summary>
    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = GetCorrelationId(context);

        context.Items[CorrelationIdHeader] = correlationId;

        context.Response.Headers[CorrelationIdHeader] = correlationId;

        using (_logger.BeginScope(
            new Dictionary<string, object>
            {
                ["CorrelationId"] = correlationId,
                ["TraceId"] = context.TraceIdentifier
            }))
        {
            await _next(context);
        }
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Gets a valid incoming correlation ID or generates a new one.
    /// </summary>
    private static string GetCorrelationId(HttpContext context)
    {
        var incomingId = context.Request.Headers[
            CorrelationIdHeader].FirstOrDefault();

        if (IsValidCorrelationId(incomingId))
        {
            return incomingId!;
        }

        return Guid.NewGuid().ToString("N");
    }

    /// <summary>
    /// Validates the length and permitted characters of a correlation ID.
    /// </summary>
    private static bool IsValidCorrelationId(string? correlationId)
    {
        if (string.IsNullOrWhiteSpace(correlationId) ||
            correlationId.Length > MaximumCorrelationIdLength)
        {
            return false;
        }

        return correlationId.All(character =>
            char.IsAsciiLetterOrDigit(character) ||
            character is '-' or '_' or '.');
    }

    #endregion
}