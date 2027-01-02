namespace EnterpriseOrderManagementSystem.Application.Abstractions.Security;

/// <summary>
/// Defines the contract for generating JWT access tokens.
/// </summary>
public interface IJwtTokenService
{
    /// <summary>
    /// Generates an access token for an authenticated user.
    /// </summary>
    AccessTokenResult CreateAccessToken(
        Guid userId,
        string email,
        IEnumerable<string> roles);
}