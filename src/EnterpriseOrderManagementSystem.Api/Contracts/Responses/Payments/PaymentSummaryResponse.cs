namespace EnterpriseOrderManagementSystem.Api.Contracts.Responses.Payments;

/// <summary>
/// Represents a lightweight payment summary returned by the API.
/// </summary>
public sealed record PaymentSummaryResponse(
    Guid Id,
    Guid OrderId,
    decimal Amount,
    string Currency,
    string PaymentMethod,
    string PaymentProvider,
    string Status,
    decimal TotalRefundedAmount,
    DateTime CreatedOnUtc,
    DateTime? AuthorizedOnUtc,
    DateTime? CapturedOnUtc,
    bool IsRefundable,
    bool IsFullyRefunded,
    bool IsTerminal);