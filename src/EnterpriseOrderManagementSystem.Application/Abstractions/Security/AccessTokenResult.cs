namespace EnterpriseOrderManagementSystem.Application.Abstractions.Security;

/// <summary>
/// Represents a generated JWT access token.
/// </summary>
public sealed record AccessTokenResult(
    string Token,
    DateTime ExpiresAtUtc);