
using EnterpriseOrderManagementSystem.Domain.Aggregates.ProductAggregate;
using EnterpriseOrderManagementSystem.Domain.Common.ValueObjects;
using EnterpriseOrderManagementSystem.Infrastructure.Persistence.Repositories;
using EnterpriseOrderManagementSystem.Infrastructure.Tests.Database;
using Xunit;

namespace EnterpriseOrderManagementSystem.Infrastructure.Tests.Repositories;

[Collection("SQL Server")]
public sealed class ProductRepositoryTests
{
    #region Fields

    private readonly SqlServerFixture _fixture;

    #endregion

    #region Constructor

    public ProductRepositoryTests(SqlServerFixture fixture)
    {
        _fixture = fixture;
    }

    #endregion

    #region Add And Get By SKU

    [Fact]
    public async Task AddAsync_ThenGetBySkuAsync_ShouldReturnProduct()
    {
        #region Arrange

        const string sku = "TEST-SKU-001";

        await using var context = _fixture.CreateDbContext();

        var repository = new ProductRepository(context);

        var product = Product.Create(
            sku,
            "Test Laptop",
            "Integration test laptop",
            Money.Create(1500m, "USD"));

        await repository.AddAsync(product);

        await context.SaveChangesAsync();

        #endregion

        #region Act

        var result = await repository.GetBySkuAsync(sku);

        #endregion

        #region Assert

        Assert.NotNull(result);

        Assert.Equal(product.Id, result.Id);
        Assert.Equal(sku, result.SKU);
        Assert.Equal("Test Laptop", result.Name);
        Assert.Equal("Integration test laptop", result.Description);
        Assert.Equal(1500m, result.Price.Amount);
        Assert.Equal("USD", result.Price.Currency);

        #endregion
    }

    #endregion

    #region Exists

    [Fact]
    public async Task ExistsBySkuAsync_WhenProductExists_ShouldReturnTrue()
    {
        #region Arrange

        const string sku = "TEST-SKU-002";

        await using var context = _fixture.CreateDbContext();

        var repository = new ProductRepository(context);

        var product = Product.Create(
            sku,
            "Test Monitor",
            "Integration test monitor",
            Money.Create(400m, "USD"));

        await repository.AddAsync(product);

        await context.SaveChangesAsync();

        #endregion

        #region Act

        var exists = await repository.ExistsBySkuAsync(sku);

        #endregion

        #region Assert

        Assert.True(exists);

        #endregion
    }

    #endregion
}
