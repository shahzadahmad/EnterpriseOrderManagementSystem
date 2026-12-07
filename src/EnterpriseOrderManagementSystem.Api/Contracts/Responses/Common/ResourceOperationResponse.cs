namespace EnterpriseOrderManagementSystem.Api.Contracts.Responses.Common;

/// <summary>
/// Represents the result of a successful resource operation.
/// </summary>
public sealed record ResourceOperationResponse(
    Guid Id,
    string Message,
    string? Status = null);