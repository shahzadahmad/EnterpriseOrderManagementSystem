namespace EnterpriseOrderManagementSystem.API.Contracts.Responses.Common;

/// <summary>
/// Represents the response returned after a successful resource operation.
/// </summary>
public sealed record OperationResponse(
    Guid Id,
    string Message,
    string? Status = null);