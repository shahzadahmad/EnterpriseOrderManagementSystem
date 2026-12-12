namespace EnterpriseOrderManagementSystem.Api.Contracts.Responses.Orders;

/// <summary>
/// Represents a lightweight order summary.
/// </summary>
public sealed record OrderSummaryResponse(
    Guid Id,
    Guid CustomerId,
    Guid WarehouseId,
    string OrderNumber,
    string Status,
    decimal TotalAmount,
    string Currency,
    DateTime CreatedOnUtc);