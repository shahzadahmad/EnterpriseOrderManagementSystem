namespace EnterpriseOrderManagementSystem.Api.Contracts.Requests.Inventory;

public sealed record CreateInventoryRequest(
    Guid ProductId,
    Guid WarehouseId,
    int ReorderLevel,
    int MaximumQuantity);
