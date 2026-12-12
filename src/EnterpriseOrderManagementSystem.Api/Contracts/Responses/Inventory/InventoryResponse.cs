namespace EnterpriseOrderManagementSystem.Api.Contracts.Responses.Inventory;

/// <summary>
/// Represents inventory for a product in a warehouse.
/// </summary>
public sealed record InventoryResponse(
    Guid Id,
    Guid ProductId,
    Guid WarehouseId,
    int AvailableQuantity,
    int ReservedQuantity,
    int ReorderLevel,
    int MaximumQuantity,
    bool IsDiscontinued,
    DateTime LastStockMovementUtc,
    int TotalQuantity,
    int RemainingCapacity,
    bool HasRemainingCapacity,
    bool NeedsReorder,
    bool IsOutOfStock,
    string Status,
    IReadOnlyCollection<InventoryTransactionResponse> Transactions);