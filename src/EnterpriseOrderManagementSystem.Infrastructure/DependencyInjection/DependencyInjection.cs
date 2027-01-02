using EnterpriseOrderManagementSystem.Application.Abstractions.Persistence;
using EnterpriseOrderManagementSystem.Application.Abstractions.Security;
using EnterpriseOrderManagementSystem.Application.Abstractions.Services;
using EnterpriseOrderManagementSystem.Application.Abstractions.Services.PaymentGateway;
using EnterpriseOrderManagementSystem.Application.Common.Interfaces;
using EnterpriseOrderManagementSystem.Domain.Repositories;
using EnterpriseOrderManagementSystem.Infrastructure.Identity.Configuration;
using EnterpriseOrderManagementSystem.Infrastructure.Identity.Entities;
using EnterpriseOrderManagementSystem.Infrastructure.Identity.Services;
using EnterpriseOrderManagementSystem.Infrastructure.Persistence.Context;
using EnterpriseOrderManagementSystem.Infrastructure.Persistence.Repositories;
using EnterpriseOrderManagementSystem.Infrastructure.Persistence.Seeding;
using EnterpriseOrderManagementSystem.Infrastructure.Persistence.Transactions;
using EnterpriseOrderManagementSystem.Infrastructure.Services.CurrentUser;
using EnterpriseOrderManagementSystem.Infrastructure.Services.DateTime;
using EnterpriseOrderManagementSystem.Infrastructure.Services.DomainEvents;
using EnterpriseOrderManagementSystem.Infrastructure.Services.Email;
using EnterpriseOrderManagementSystem.Infrastructure.Services.Payment;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EnterpriseOrderManagementSystem.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        #region Database

        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlServer(
                configuration.GetConnectionString(
                    "DefaultConnection"));
        });

        #endregion

        #region Identity

        services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;

                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;

                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan =
                    TimeSpan.FromMinutes(15);
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        #endregion

        #region JWT Authentication

        services
            .AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.Issuer),
                "JWT issuer is required.")
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.Audience),
                "JWT audience is required.")
            .Validate(
                options =>
                {
                    if (string.IsNullOrWhiteSpace(options.SecretKey))
                    {
                        return false;
                    }

                    try
                    {
                        return Convert.FromBase64String(
                            options.SecretKey).Length >= 32;
                    }
                    catch (FormatException)
                    {
                        return false;
                    }
                },
                "JWT secret must be valid Base64 containing at least 32 bytes.")
            .Validate(
                options => options.AccessTokenExpirationMinutes > 0,
                "JWT expiration must be greater than zero.")
            .ValidateOnStart();

        services.AddScoped<IJwtTokenService, JwtTokenService>();

        #endregion

        #region Write Repositories

        services.AddScoped<
            ICustomerRepository,
            CustomerRepository>();

        services.AddScoped<
            IProductRepository,
            ProductRepository>();

        services.AddScoped<
            IOrderRepository,
            OrderRepository>();

        services.AddScoped<
            IInventoryRepository,
            InventoryRepository>();

        services.AddScoped<
            IPaymentRepository,
            PaymentRepository>();

        #endregion

        #region Read Repository

        services.AddScoped(
            typeof(IReadRepository<>),
            typeof(EfReadRepository<>));

        #endregion

        #region Unit Of Work

        services.AddScoped<
            IUnitOfWork,
            UnitOfWork>();

        #endregion

        #region Domain Events

        services.AddScoped<
            IDomainEventDispatcher,
            DomainEventDispatcher>();

        #endregion

        #region Current User

        services.AddHttpContextAccessor();

        services.AddScoped<
            ICurrentUserService,
            CurrentUserService>();

        #endregion

        #region Date Time

        services.AddSingleton<
            IDateTimeProvider,
            DateTimeProvider>();

        #endregion

        #region Email

        services.Configure<EmailOptions>(
            configuration.GetSection("Email"));

        services.AddTransient<IEmailService, SmtpEmailService>();

        #endregion

        #region Payment Gateway

        services.AddScoped<
            IPaymentGateway,
            MockPaymentGateway>();

        #endregion

        #region Database Seeding

        services.AddScoped<
            DatabaseSeeder>();

        #endregion

        return services;
    }
}