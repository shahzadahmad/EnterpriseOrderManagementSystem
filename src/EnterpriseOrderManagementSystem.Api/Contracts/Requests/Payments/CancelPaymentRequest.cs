using System.ComponentModel.DataAnnotations;

namespace EnterpriseOrderManagementSystem.Api.Contracts.Requests.Payments;

public sealed record CancelPaymentRequest
{
    [Required]
    [StringLength(500, MinimumLength = 1)]
    public string Reason { get; init; } = string.Empty;
}