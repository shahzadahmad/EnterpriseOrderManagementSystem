using EnterpriseOrderManagementSystem.Application.Abstractions.Security;
using EnterpriseOrderManagementSystem.Infrastructure.Identity.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EnterpriseOrderManagementSystem.Infrastructure.Identity.Services;

/// <summary>
/// Generates signed JWT access tokens.
/// </summary>
public sealed class JwtTokenService : IJwtTokenService
{
    #region Fields

    private readonly JwtOptions _options;

    #endregion

    #region Constructor

    public JwtTokenService(IOptions<JwtOptions> options)
    {
        _options = options.Value;
    }

    #endregion

    #region Public Methods

    /// <inheritdoc />
    public AccessTokenResult CreateAccessToken(
        Guid userId,
        string email,
        IEnumerable<string> roles)
    {
        var now = DateTime.UtcNow;

        var expiresAtUtc = now.AddMinutes(
            _options.AccessTokenExpirationMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(JwtRegisteredClaimNames.Email, email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        claims.AddRange(
            roles
                .Where(role => !string.IsNullOrWhiteSpace(role))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Select(role => new Claim(ClaimTypes.Role, role)));

        var securityKey = new SymmetricSecurityKey(
            Convert.FromBase64String(_options.SecretKey));

        var signingCredentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: now,
            expires: expiresAtUtc,
            signingCredentials: signingCredentials);

        var tokenString = new JwtSecurityTokenHandler()
            .WriteToken(token);

        return new AccessTokenResult(
            tokenString,
            expiresAtUtc);
    }

    #endregion
}