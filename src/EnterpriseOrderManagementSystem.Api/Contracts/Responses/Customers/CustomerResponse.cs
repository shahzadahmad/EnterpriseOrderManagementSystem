
namespace EnterpriseOrderManagementSystem.Api.Contracts.Responses.Customers;

/// <summary>
/// Represents a customer returned by the API.
/// </summary>
public sealed record CustomerResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string PhoneCountryCode,
    string PhoneNationalNumber,
    string Street,
    string City,
    string State,
    string Country,
    string PostalCode,
    string Status,
    DateTime RegisteredOnUtc);
