namespace EnterpriseOrderManagementSystem.Infrastructure.Identity.Configuration;

/// <summary>
/// Defines JWT authentication configuration.
/// </summary>
public sealed class JwtOptions
{
    #region Constants

    public const string SectionName = "Authentication:Jwt";

    #endregion

    #region Properties

    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    public string SecretKey { get; set; } = string.Empty;

    public int AccessTokenExpirationMinutes { get; set; } = 15;

    #endregion
}