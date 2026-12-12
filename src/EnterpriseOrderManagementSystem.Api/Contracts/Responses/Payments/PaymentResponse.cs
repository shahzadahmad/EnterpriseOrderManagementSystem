namespace EnterpriseOrderManagementSystem.Api.Contracts.Responses.Payments;

/// <summary>
/// Represents complete payment details returned by the API.
/// </summary>
public sealed record PaymentResponse(
    Guid Id,
    Guid OrderId,
    decimal Amount,
    string Currency,
    string PaymentMethod,
    string PaymentProvider,
    string Status,
    string? ProviderReference,
    string? AuthorizationCode,
    string? FailureCode,
    string? FailureReason,
    string? CancellationReason,
    decimal TotalRefundedAmount,
    DateTime CreatedOnUtc,
    DateTime? AuthorizedOnUtc,
    DateTime? CapturedOnUtc,
    DateTime? SettledOnUtc,
    DateTime? RefundedOnUtc,
    DateTime? CancelledOnUtc,
    DateTime? FailedOnUtc,
    decimal RemainingRefundableAmount,
    bool IsRefundable,
    bool IsFullyRefunded,
    bool IsTerminal,
    IReadOnlyCollection<PaymentTransactionResponse> Transactions);