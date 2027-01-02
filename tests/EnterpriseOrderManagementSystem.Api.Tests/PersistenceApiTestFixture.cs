
using EnterpriseOrderManagementSystem.Application.Abstractions.Services;
using EnterpriseOrderManagementSystem.Infrastructure.Persistence.Context;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Data.SqlClient;
using System.Text;
using Testcontainers.MsSql;

namespace EnterpriseOrderManagementSystem.Api.Tests;

public sealed class PersistenceApiTestFixture : IAsyncLifetime
{
    #region Constants

    private const string TestJwtSecret =
        "TestOnlyJwtSecretKeyForPersistenceIntegrationTests2027";

    #endregion

    #region Fields

    private readonly MsSqlContainer _sqlServer =
        new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
            .Build();

    private WebApplicationFactory<Program> _factory = null!;

    #endregion

    #region Properties

    public HttpClient Client { get; private set; } = null!;

    #endregion

    #region Initialization

    public async Task InitializeAsync()
    {
        await _sqlServer.StartAsync();

        var sqlConnectionStringBuilder =
            new SqlConnectionStringBuilder(_sqlServer.GetConnectionString())
            {
                InitialCatalog = "EnterpriseOrderManagementSystem_Test"
            };

        var connectionString =
            sqlConnectionStringBuilder.ConnectionString;

        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");

                builder.ConfigureAppConfiguration((_, configuration) =>
                {
                    configuration.AddInMemoryCollection(
                        new Dictionary<string, string?>
                        {
                            // Database configuration.
                            ["ConnectionStrings:DefaultConnection"] =
                                connectionString,

                            // JWT configuration for integration tests.
                            ["Authentication:Jwt:Issuer"] =
                                "EnterpriseOrderManagementSystem",

                            ["Authentication:Jwt:Audience"] =
                                "EnterpriseOrderManagementSystem.Api",

                            ["Authentication:Jwt:SecretKey"] =
                                Convert.ToBase64String(
                                    Encoding.UTF8.GetBytes(TestJwtSecret)),

                            ["Authentication:Jwt:AccessTokenExpirationMinutes"] =
                                "15"
                        });
                });

                builder.ConfigureTestServices(services =>
                {
                    // Prevent real SMTP calls while preserving
                    // customer registration and domain event handling.
                    services.RemoveAll<IEmailService>();

                    services.AddSingleton<
                        IEmailService,
                        NoOpEmailService>();
                });

                builder.ConfigureLogging(logging =>
                {
                    logging.AddConsole();
                    logging.SetMinimumLevel(LogLevel.Information);
                });
            });

        // Start the application using the test configuration.
        Client = _factory.CreateClient();

        Client.Timeout = TimeSpan.FromMinutes(10);

        // Apply real EF Core migrations to the disposable database.
        await using var scope =
            _factory.Services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        await dbContext.Database.MigrateAsync();
    }

    #endregion

    #region Disposal

    public async Task DisposeAsync()
    {
        Client?.Dispose();

        if (_factory is not null)
        {
            await _factory.DisposeAsync();
        }

        await _sqlServer.DisposeAsync();
    }

    #endregion
}

#region Test Services

internal sealed class NoOpEmailService : IEmailService
{
    public Task SendAsync(
        string recipient,
        string subject,
        string body,
        CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}

#endregion