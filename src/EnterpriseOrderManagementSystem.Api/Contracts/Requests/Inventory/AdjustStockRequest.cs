namespace EnterpriseOrderManagementSystem.Api.Contracts.Requests.Inventory;

public sealed record AdjustStockRequest(
    int NewAvailableQuantity,
    string Reference,
    string Reason);
