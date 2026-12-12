
using EnterpriseOrderManagementSystem.Api.Contracts.Responses.Common;
using EnterpriseOrderManagementSystem.Api.Contracts.Responses.Customers;
using EnterpriseOrderManagementSystem.Api.Contracts.Responses.Inventory;
using EnterpriseOrderManagementSystem.Api.Contracts.Responses.Orders;
using EnterpriseOrderManagementSystem.Api.Contracts.Responses.Payments;
using EnterpriseOrderManagementSystem.Api.Contracts.Responses.Products;
using EnterpriseOrderManagementSystem.Application.Common.Models;
using EnterpriseOrderManagementSystem.Application.DTOs.Customers;
using EnterpriseOrderManagementSystem.Application.DTOs.Inventory;
using EnterpriseOrderManagementSystem.Application.DTOs.Orders;
using EnterpriseOrderManagementSystem.Application.DTOs.Payments;
using EnterpriseOrderManagementSystem.Application.DTOs.Products;

namespace EnterpriseOrderManagementSystem.Api.Contracts.Mappings;

public static class ApiResponseMapping
{
    public static PagedResponse<TDestination> ToPagedResponse<TSource, TDestination>(
    this PaginatedResult<TSource> result,
    Func<TSource, TDestination> mapper)
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(mapper);

        return new PagedResponse<TDestination>(
            result.Items.Select(mapper).ToArray(),
            result.PageNumber,
            result.PageSize,
            result.TotalCount,
            result.TotalPages,
            result.HasPreviousPage,
            result.HasNextPage);
    }

    #region [Customer Mapping]

    public static CustomerResponse ToResponse(this CustomerDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        return new CustomerResponse(
            dto.Id,
            dto.FirstName,
            dto.LastName,
            dto.Email,
            dto.PhoneCountryCode,
            dto.PhoneNationalNumber,
            dto.Street,
            dto.City,
            dto.State,
            dto.Country,
            dto.PostalCode,
            dto.Status.ToString(),
            dto.RegisteredOnUtc);
    }

    #endregion

    #region [Product Mapping]

    public static ProductResponse ToResponse(this ProductDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        return new ProductResponse(
            dto.Id,
            dto.SKU,
            dto.Name,
            dto.Description,
            dto.Price,
            dto.Currency,
            dto.Status.ToString(),
            dto.CreatedOnUtc);
    }

    #endregion

    #region [Inventory Mapping]

    public static InventoryResponse ToResponse(this InventoryDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        return new InventoryResponse(
            dto.Id,
            dto.ProductId,
            dto.WarehouseId,
            dto.AvailableQuantity,
            dto.ReservedQuantity,
            dto.ReorderLevel,
            dto.MaximumQuantity,
            dto.IsDiscontinued,
            dto.LastStockMovementUtc,
            dto.TotalQuantity,
            dto.RemainingCapacity,
            dto.HasRemainingCapacity,
            dto.NeedsReorder,
            dto.IsOutOfStock,
            dto.Status.ToString(),
            dto.Transactions
                .Select(x => x.ToResponse())
                .ToArray());
    }

    public static InventoryTransactionResponse ToResponse(
        this InventoryTransactionDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        return new InventoryTransactionResponse(
            dto.Id,
            dto.MovementType.ToString(),
            dto.Quantity,
            dto.AvailableQuantityBefore,
            dto.AvailableQuantityAfter,
            dto.ReservedQuantityBefore,
            dto.ReservedQuantityAfter,
            dto.Reference,
            dto.Reason,
            dto.OccurredOnUtc);
    }

    #endregion

    #region [Order Mapping]

    public static OrderSummaryResponse ToSummaryResponse(this OrderDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        return new OrderSummaryResponse(
            dto.Id,
            dto.CustomerId,
            dto.WarehouseId,
            dto.OrderNumber,
            dto.Status.ToString(),
            dto.TotalAmount,
            dto.Currency,
            dto.CreatedOnUtc);
    }

    public static OrderResponse ToResponse(this OrderDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        return new OrderResponse(
            dto.Id,
            dto.CustomerId,
            dto.WarehouseId,
            dto.OrderNumber,
            dto.Status.ToString(),
            dto.TotalAmount,
            dto.Currency,
            dto.CreatedOnUtc,
            dto.CancelledOnUtc,
            dto.CancellationReason,
            dto.Items
                .Select(x => x.ToResponse())
                .ToArray());
    }

    private static OrderItemResponse ToResponse(
        this OrderItemDto dto)
    {
        return new OrderItemResponse(
            dto.ProductId,
            dto.ProductName,
            dto.UnitPrice,
            dto.Currency,
            dto.Quantity,
            dto.LineTotal);
    }

    #endregion

    #region [Payment Mapping]

    /// <summary>
    /// Maps a PaymentDto to a lightweight payment summary.
    /// Transaction history is intentionally excluded.
    /// </summary>
    public static PaymentSummaryResponse ToSummaryResponse(
        this PaymentDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        return new PaymentSummaryResponse(
            dto.Id,
            dto.OrderId,
            dto.Amount,
            dto.Currency,
            dto.PaymentMethod.ToString(),
            dto.PaymentProvider.ToString(),
            dto.Status.ToString(),
            dto.TotalRefundedAmount,
            dto.CreatedOnUtc,
            dto.AuthorizedOnUtc,
            dto.CapturedOnUtc,
            dto.IsRefundable,
            dto.IsFullyRefunded,
            dto.IsTerminal);
    }

    /// <summary>
    /// Maps a PaymentDto to complete payment details.
    /// Includes the complete transaction history.
    /// </summary>
    public static PaymentResponse ToResponse(
        this PaymentDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        return new PaymentResponse(
            dto.Id,
            dto.OrderId,
            dto.Amount,
            dto.Currency,
            dto.PaymentMethod.ToString(),
            dto.PaymentProvider.ToString(),
            dto.Status.ToString(),
            dto.ProviderReference,
            dto.AuthorizationCode,
            dto.FailureCode,
            dto.FailureReason,
            dto.CancellationReason,
            dto.TotalRefundedAmount,
            dto.CreatedOnUtc,
            dto.AuthorizedOnUtc,
            dto.CapturedOnUtc,
            dto.SettledOnUtc,
            dto.RefundedOnUtc,
            dto.CancelledOnUtc,
            dto.FailedOnUtc,
            dto.RemainingRefundableAmount,
            dto.IsRefundable,
            dto.IsFullyRefunded,
            dto.IsTerminal,
            dto.Transactions
                .Select(x => x.ToResponse())
                .ToArray());
    }

    /// <summary>
    /// Maps a payment transaction DTO to its API response.
    /// </summary>
    private static PaymentTransactionResponse ToResponse(
        this PaymentTransactionDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        return new PaymentTransactionResponse(
            dto.Id,
            dto.TransactionType.ToString(),
            dto.Amount,
            dto.Currency,
            dto.ProviderReference,
            dto.Reason,
            dto.OccurredOnUtc);
    }

    #endregion
}
