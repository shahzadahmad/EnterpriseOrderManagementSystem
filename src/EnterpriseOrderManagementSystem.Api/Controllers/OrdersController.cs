
using EnterpriseOrderManagementSystem.Api.Contracts.Mappings;
using EnterpriseOrderManagementSystem.Api.Contracts.Requests.Orders;
using EnterpriseOrderManagementSystem.Api.Contracts.Responses.Common;
using EnterpriseOrderManagementSystem.Api.Contracts.Responses.Orders;
using EnterpriseOrderManagementSystem.API.Contracts.Common;
using EnterpriseOrderManagementSystem.Application.Common.Models;
using EnterpriseOrderManagementSystem.Application.Features.Orders.Commands;
using EnterpriseOrderManagementSystem.Application.Features.Orders.Queries;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseOrderManagementSystem.API.Controllers;

[Route("api/[controller]")]
public sealed class OrdersController : BaseApiController
{
    public OrdersController(MediatR.ISender sender) : base(sender)
    {
    }

    #region Create Order

    /// <summary>Creates a pending order for an existing customer.</summary>
    [HttpPost]
    [ProducesResponseType(
        typeof(ResourceCreatedResponse),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResourceCreatedResponse>> Create(
        [FromBody] CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateOrderCommand(
            request.CustomerId,
            request.WarehouseId);

        var orderId = await Sender.Send(command, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = orderId },
            new ResourceCreatedResponse(orderId));
    }

    #endregion

    #region Get Order By Id

    /// <summary>Retrieves an order, including its items.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(
        typeof(OrderResponse), 
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderResponse>> GetById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var order = await Sender.Send(
            new GetOrderByIdQuery(id),
            cancellationToken);

        if (order is null)
        {
            return NotFound();
        }

        return Ok(order.ToResponse());
    }

    #endregion

    #region Get Orders

    /// <summary>Retrieves orders using pagination.</summary>
    [HttpGet]
    [ProducesResponseType(
        typeof(PagedResponse<OrderSummaryResponse>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponse<OrderSummaryResponse>>> GetAll(
        [FromQuery] PaginationQuery pagination,
        CancellationToken cancellationToken = default)
    {
        if (pagination.PageNumber < 1 || pagination.PageSize < 1 || pagination.PageSize > 100)
        {
            return BadRequest(new
            {
                message = "pageNumber must be at least 1, and pageSize must be between 1 and 100."
            });
        }

        var request = new PaginationRequest(
            pagination.PageNumber,
            pagination.PageSize);

        var result = await Sender.Send(
            new GetOrdersQuery(request),
            cancellationToken);

        return Ok(result.ToPagedResponse(x => x.ToSummaryResponse()));
    }

    #endregion

    #region Add Order Item

    /// <summary>Adds a product to a pending order.</summary>
    [HttpPost("{id:guid}/items")]
    [ProducesResponseType(
        typeof(ResourceOperationResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResourceOperationResponse>> AddItem(
        [FromRoute] Guid id,
        [FromBody] AddOrderItemRequest request,
        CancellationToken cancellationToken)
    {
        var command = new AddOrderItemCommand(
            id,
            request.ProductId,
            request.Quantity);

        var orderId = await Sender.Send(command, cancellationToken);

        return Ok(new ResourceOperationResponse(
            orderId,
            "Order item added successfully.",
            null));
    }

    #endregion

    #region Confirm Order

    /// <summary>Confirms a pending order.</summary>
    [HttpPatch("{id:guid}/confirm")]
    [ProducesResponseType(
        typeof(ResourceOperationResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResourceOperationResponse>> Confirm(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var orderId = await Sender.Send(
            new ConfirmOrderCommand(id),
            cancellationToken);

        return Ok(new ResourceOperationResponse(
            orderId,
            "Order confirmed successfully.",
            "Confirmed"));
    }

    #endregion

    #region Cancel Order

    /// <summary>Cancels an order with a reason.</summary>
    [HttpPatch("{id:guid}/cancel")]
    [ProducesResponseType(
        typeof(ResourceOperationResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResourceOperationResponse>> Cancel(
        [FromRoute] Guid id,
        [FromBody] CancelOrderRequest request,
        CancellationToken cancellationToken)
    {
        var orderId = await Sender.Send(
            new CancelOrderCommand(id, request.Reason),
            cancellationToken);

        return Ok(new ResourceOperationResponse(
            orderId,
            "Order cancelled successfully.",
            "Cancelled"));
    }

    #endregion

    #region Ship Order

    /// <summary>Marks a confirmed order as shipped.</summary>
    [HttpPatch("{id:guid}/ship")]
    [ProducesResponseType(
        typeof(ResourceOperationResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResourceOperationResponse>> Ship(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var orderId = await Sender.Send(
            new ShipOrderCommand(id),
            cancellationToken);

        return Ok(new ResourceOperationResponse(
            orderId,
            "Order shipped successfully.",
            "Shipped"));
    }

    #endregion

    #region Deliver Order

    /// <summary>Marks a shipped order as delivered.</summary>
    [HttpPatch("{id:guid}/deliver")]
    [ProducesResponseType(
        typeof(ResourceOperationResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResourceOperationResponse>> Deliver(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var orderId = await Sender.Send(
            new DeliverOrderCommand(id),
            cancellationToken);

        return Ok(new ResourceOperationResponse(
            orderId,
            "Order delivered successfully.",
            "Delivered"));
    }

    #endregion
}