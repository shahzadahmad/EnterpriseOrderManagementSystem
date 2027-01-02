
using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;

namespace EnterpriseOrderManagementSystem.Api.Tests;

public sealed class ApiTestFactory : WebApplicationFactory<Program>
{
    #region Constants

    private const string TestJwtSecret = "TestOnly-JWT-Secret-Key-At-Least-32-Bytes";

    #endregion

    #region Properties

    public Mock<ISender> SenderMock { get; } = new();

    #endregion

    #region Web Host Configuration

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        // Configure JWT settings for integration tests.
        builder.ConfigureAppConfiguration((context, configuration) =>
        {
            var testJwtSecret = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(TestJwtSecret));

            var jwtSettings = new Dictionary<string, string?>
            {
                ["Authentication:Jwt:Issuer"] = "EnterpriseOrderManagementSystem",

                ["Authentication:Jwt:Audience"] = "EnterpriseOrderManagementSystem.Api",

                ["Authentication:Jwt:SecretKey"] = testJwtSecret,

                ["Authentication:Jwt:AccessTokenExpirationMinutes"] = "15"
            };

            configuration.AddInMemoryCollection(jwtSettings);
        });

        // Replace application services with test implementations.
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<ISender>();

            services.AddSingleton(SenderMock.Object);
        });
    }

    #endregion
}
