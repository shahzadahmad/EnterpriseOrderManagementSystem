
namespace EnterpriseOrderManagementSystem.Api.Contracts.Responses.Common;

/// <summary>
/// Represents a paginated API response.
/// </summary>
public sealed record PagedResponse<T>(
    IReadOnlyCollection<T> Items,
    int PageNumber,
    int PageSize,
    int TotalCount,
    int TotalPages,
    bool HasPreviousPage,
    bool HasNextPage);
