using EnterpriseOrderManagementSystem.Domain.Aggregates.CustomerAggregate;
using EnterpriseOrderManagementSystem.Domain.Aggregates.InventoryAggregate;
using EnterpriseOrderManagementSystem.Domain.Aggregates.OrderAggregate;
using EnterpriseOrderManagementSystem.Domain.Aggregates.PaymentAggregate;
using EnterpriseOrderManagementSystem.Domain.Aggregates.ProductAggregate;
using EnterpriseOrderManagementSystem.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseOrderManagementSystem.Infrastructure.Persistence.Context;

/// <summary>
/// Application database context containing domain and Identity persistence.
/// </summary>
public sealed class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    #region Constructor

    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    #endregion

    #region Domain DbSets

    public DbSet<Customer> Customers =>
        Set<Customer>();

    public DbSet<Product> Products =>
        Set<Product>();

    public DbSet<Order> Orders =>
        Set<Order>();

    public DbSet<Inventory> Inventories =>
        Set<Inventory>();

    public DbSet<Payment> Payments =>
        Set<Payment>();

    #endregion

    #region Model Configuration

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);
    }

    #endregion
}