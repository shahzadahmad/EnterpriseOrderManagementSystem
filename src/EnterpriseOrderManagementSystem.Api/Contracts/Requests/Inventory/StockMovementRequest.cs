namespace EnterpriseOrderManagementSystem.Api.Contracts.Requests.Inventory;

public sealed record StockMovementRequest(
    int Quantity,
    string Reference,
    string Reason);
