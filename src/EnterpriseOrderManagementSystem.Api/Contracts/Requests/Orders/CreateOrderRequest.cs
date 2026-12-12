using System.ComponentModel.DataAnnotations;

namespace EnterpriseOrderManagementSystem.Api.Contracts.Requests.Orders;

public sealed record CreateOrderRequest
{
    [Required]
    public Guid CustomerId { get; init; }

    [Required]
    public Guid WarehouseId { get; init; }
}
