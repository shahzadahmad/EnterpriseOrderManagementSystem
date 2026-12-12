namespace EnterpriseOrderManagementSystem.Api.Contracts.Responses.Payments;

/// <summary>
/// Represents an individual payment transaction.
/// </summary>
public sealed record PaymentTransactionResponse(
    Guid Id,
    string TransactionType,
    decimal Amount,
    string Currency,
    string ProviderReference,
    string Reason,
    DateTime OccurredOnUtc);