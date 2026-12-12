
namespace EnterpriseOrderManagementSystem.Api.Contracts.Responses.Products;

/// <summary>
/// Represents a product returned by the API.
/// </summary>
public sealed record ProductResponse(
    Guid Id,
    string SKU,
    string Name,
    string Description,
    decimal Price,
    string Currency,
    string Status,
    DateTime CreatedOnUtc);
