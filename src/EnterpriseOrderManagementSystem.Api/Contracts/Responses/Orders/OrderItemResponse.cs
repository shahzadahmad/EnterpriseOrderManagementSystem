namespace EnterpriseOrderManagementSystem.Api.Contracts.Responses.Orders;

/// <summary>
/// Represents an item belonging to an order.
/// </summary>
public sealed record OrderItemResponse(
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    string Currency,
    int Quantity,
    decimal LineTotal);