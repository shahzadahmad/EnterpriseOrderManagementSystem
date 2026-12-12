
using EnterpriseOrderManagementSystem.Api.Contracts.Mappings;
using EnterpriseOrderManagementSystem.Api.Contracts.Requests.Inventory;
using EnterpriseOrderManagementSystem.Api.Contracts.Responses.Common;
using EnterpriseOrderManagementSystem.Api.Contracts.Responses.Inventory;
using EnterpriseOrderManagementSystem.API.Contracts.Common;
using EnterpriseOrderManagementSystem.Application.Common.Models;
using EnterpriseOrderManagementSystem.Application.Features.Inventory.Commands;
using EnterpriseOrderManagementSystem.Application.Features.Inventory.Queries;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseOrderManagementSystem.API.Controllers;

[Route("api/[controller]")]
public sealed class InventoriesController : BaseApiController
{
    public InventoriesController(MediatR.ISender sender)
        : base(sender)
    {
    }

    /// <summary>Creates inventory for a product in a warehouse.</summary>
    [HttpPost]
    [ProducesResponseType(
        typeof(ResourceCreatedResponse),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResourceCreatedResponse>> Create(
        [FromBody] CreateInventoryRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateInventoryCommand(
            request.ProductId,
            request.WarehouseId,
            request.ReorderLevel,
            request.MaximumQuantity);

        var inventoryId = await Sender.Send(command, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = inventoryId },
            new ResourceCreatedResponse(inventoryId));
    }

    /// <summary>Retrieves inventory, including its transactions.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(
        typeof(InventoryResponse), 
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InventoryResponse>> GetById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var inventory = await Sender.Send(
            new GetInventoryByIdQuery(id),
            cancellationToken);

        if (inventory is null)
        {
            return NotFound();
        }

        return Ok(inventory.ToResponse());
    }

    /// <summary>Retrieves inventory using pagination.</summary>
    [HttpGet]
    [ProducesResponseType(
        typeof(PaginatedResult<InventoryResponse>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponse<InventoryResponse>>> GetAll(
       [FromQuery] PaginationQuery pagination,
        CancellationToken cancellationToken = default)
    {
        if (pagination.PageNumber < 1 || pagination.PageSize < 1 || pagination.PageSize > 100)
        {
            return BadRequest(new
            {
                message = "PageNumber must be at least 1, and PageSize must be between 1 and 100."
            });
        }

        var request = new PaginationRequest(
            pagination.PageNumber,
            pagination.PageSize);

        var result = await Sender.Send(
            new GetInventoriesQuery(request),
            cancellationToken);

        return Ok(result.ToPagedResponse(x => x.ToResponse()));
    }

    /// <summary>Receives stock into inventory.</summary>
    [HttpPost("{id:guid}/receive")]
    [ProducesResponseType(
        typeof(ResourceOperationResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResourceOperationResponse>> ReceiveStock(    
        [FromRoute] Guid id,
        [FromBody] StockMovementRequest request,
        CancellationToken cancellationToken)
    {
        var inventoryId = await Sender.Send(
            new ReceiveStockCommand(
                id,
                request.Quantity,
                request.Reference,
                request.Reason),
            cancellationToken);
        
        return Ok(new ResourceOperationResponse(
            inventoryId,
            "Stock received successfully.",
            "Received"));
    }

    /// <summary>Reserves available stock.</summary>
    [HttpPost("{id:guid}/reserve")]
    [ProducesResponseType(
        typeof(ResourceOperationResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResourceOperationResponse>> ReserveStock(
        [FromRoute] Guid id,
        [FromBody] StockMovementRequest request,
        CancellationToken cancellationToken)
    {
        var inventoryId = await Sender.Send(
            new ReserveStockCommand(
                id,
                request.Quantity,
                request.Reference,
                request.Reason),
            cancellationToken);
        
        return Ok(new ResourceOperationResponse(
            inventoryId,
            "Stock reserved successfully.",
            "Reserved"));
    }

    /// <summary>Releases previously reserved stock.</summary>
    [HttpPost("{id:guid}/release")]
    [ProducesResponseType(
        typeof(ResourceOperationResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResourceOperationResponse>> ReleaseReservedStock(    
        [FromRoute] Guid id,
        [FromBody] StockMovementRequest request,
        CancellationToken cancellationToken)
    {
        var inventoryId = await Sender.Send(
            new ReleaseReservedStockCommand(
                id,
                request.Quantity,
                request.Reference,
                request.Reason),
            cancellationToken);

        return Ok(new ResourceOperationResponse(
            inventoryId,
            "Reserved stock released successfully.",
            "Released"));
    }

    /// <summary>Commits a stock reservation.</summary>
    [HttpPost("{id:guid}/commit")]
    [ProducesResponseType(
        typeof(ResourceOperationResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResourceOperationResponse>> CommitReservation(
        [FromRoute] Guid id,
        [FromBody] StockMovementRequest request,
        CancellationToken cancellationToken)
    {
        var inventoryId = await Sender.Send(
            new CommitReservationCommand(
                id,
                request.Quantity,
                request.Reference,
                request.Reason),
            cancellationToken);

        return Ok(new ResourceOperationResponse(
            inventoryId,
            "Stock reservation committed successfully.",
            "Committed"));
    }

    /// <summary>Adjusts the available stock quantity.</summary>
    [HttpPatch("{id:guid}/adjust")]
    [ProducesResponseType(
        typeof(ResourceOperationResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResourceOperationResponse>> AdjustStock(    
        [FromRoute] Guid id,
        [FromBody] AdjustStockRequest request,
        CancellationToken cancellationToken)
    {
        var inventoryId = await Sender.Send(
            new AdjustStockCommand(
                id,
                request.NewAvailableQuantity,
                request.Reference,
                request.Reason),
            cancellationToken);
        
        return Ok(new ResourceOperationResponse(
            inventoryId,
            "Inventory stock adjusted successfully.",
            "Adjusted"));
    }

    /// <summary>Discontinues an inventory record.</summary>
    [HttpPatch("{id:guid}/discontinue")]
    [ProducesResponseType(
        typeof(ResourceOperationResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResourceOperationResponse>> Discontinue(    
        [FromRoute] Guid id,
        [FromBody] DiscontinueInventoryRequest request,
        CancellationToken cancellationToken)
    {
        var inventoryId = await Sender.Send(
            new DiscontinueInventoryCommand(id, request.Reason),
            cancellationToken);
        
        return Ok(new ResourceOperationResponse(
            inventoryId,
            "Inventory stock discontinued successfully.",
            "Discontinued"));
    }

    /// <summary>Reactivates a discontinued inventory record.</summary>
    [HttpPatch("{id:guid}/reactivate")]
    [ProducesResponseType(
        typeof(ResourceOperationResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResourceOperationResponse>> Reactivate(    
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var inventoryId = await Sender.Send(
            new ReactivateInventoryCommand(id),
            cancellationToken);
        
        return Ok(new ResourceOperationResponse(
            inventoryId,
            "Inventory stock reactivated successfully.",
            "Reactivated"));
    }
}
