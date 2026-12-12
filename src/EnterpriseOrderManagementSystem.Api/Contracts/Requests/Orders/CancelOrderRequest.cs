using System.ComponentModel.DataAnnotations;

namespace EnterpriseOrderManagementSystem.Api.Contracts.Requests.Orders;

public sealed record CancelOrderRequest
{
    [Required]
    [StringLength(500, MinimumLength = 1)]
    public string Reason { get; init; } = string.Empty;
}
