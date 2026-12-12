namespace EnterpriseOrderManagementSystem.Api.Contracts.Responses.Orders;

/// <summary>
/// Represents complete order details.
/// </summary>
public sealed record OrderResponse(
    Guid Id,
    Guid CustomerId,
    Guid WarehouseId,
    string OrderNumber,
    string Status,
    decimal TotalAmount,
    string Currency,
    DateTime CreatedOnUtc,
    DateTime? CancelledOnUtc,
    string? CancellationReason,
    IReadOnlyCollection<OrderItemResponse> Items);