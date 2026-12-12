namespace EnterpriseOrderManagementSystem.Api.Contracts.Responses.Inventory;

/// <summary>
/// Represents an inventory stock movement returned by the API.
/// </summary>
public sealed record InventoryTransactionResponse(
    Guid Id,
    string MovementType,
    int Quantity,
    int AvailableQuantityBefore,
    int AvailableQuantityAfter,
    int ReservedQuantityBefore,
    int ReservedQuantityAfter,
    string Reference,
    string Reason,
    DateTime OccurredOnUtc);