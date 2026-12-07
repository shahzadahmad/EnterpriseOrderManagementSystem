namespace EnterpriseOrderManagementSystem.Api.Contracts.Responses.Common;

/// <summary>
/// Represents the response returned after successfully creating a resource.
/// </summary>
public sealed record ResourceCreatedResponse(Guid Id);