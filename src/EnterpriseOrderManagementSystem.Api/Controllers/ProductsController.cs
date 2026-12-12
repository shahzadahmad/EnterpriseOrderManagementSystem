
using EnterpriseOrderManagementSystem.Api.Contracts.Mappings;
using EnterpriseOrderManagementSystem.Api.Contracts.Requests.Products;
using EnterpriseOrderManagementSystem.Api.Contracts.Responses.Common;
using EnterpriseOrderManagementSystem.Api.Contracts.Responses.Products;
using EnterpriseOrderManagementSystem.API.Contracts.Common;
using EnterpriseOrderManagementSystem.Application.Common.Models;
using EnterpriseOrderManagementSystem.Application.Features.Products.Commands;
using EnterpriseOrderManagementSystem.Application.Features.Products.Queries;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseOrderManagementSystem.API.Controllers;

[Route("api/[controller]")]
public sealed class ProductsController : BaseApiController
{
    public ProductsController(MediatR.ISender sender)
        : base(sender)
    {
    }

    #region Create Product

    /// <summary>Creates a new product.</summary>
    [HttpPost]
    [ProducesResponseType(
        typeof(ResourceCreatedResponse),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResourceCreatedResponse>> Create(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateProductCommand(
            request.SKU,
            request.Name,
            request.Description,
            request.Price,
            request.Currency);

        var productId = await Sender.Send(command, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = productId },
            new ResourceCreatedResponse(productId));
    }

    #endregion

    #region Get Product By Id

    /// <summary>Retrieves a product by its identifier.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(
        typeof(ProductResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductResponse>> GetById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var product = await Sender.Send(
            new GetProductByIdQuery(id),
            cancellationToken);

        if (product is null)
        {
            return NotFound();
        }

        return Ok(product.ToResponse());
    }

    #endregion

    #region Get Products

    /// <summary>Retrieves products using pagination.</summary>
    [HttpGet]
    [ProducesResponseType(
        typeof(PaginatedResult<ProductResponse>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponse<ProductResponse>>> GetAll(
    [FromQuery] PaginationQuery pagination,
    CancellationToken cancellationToken = default)
    {
        var request = new PaginationRequest(
            pagination.PageNumber,
            pagination.PageSize);

        var result = await Sender.Send(
            new GetProductsQuery(request),
            cancellationToken);

        return Ok(result.ToPagedResponse(x => x.ToResponse()));
    }

    #endregion

    #region Update Product

    /// <summary>Updates a product's name and description.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(
        typeof(ResourceOperationResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResourceOperationResponse>> Update(
        [FromRoute] Guid id,
        [FromBody] UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var productId = await Sender.Send(
            new UpdateProductCommand(
                id,
                request.Name,
                request.Description),
            cancellationToken);

        return Ok(new ResourceOperationResponse(
           productId,
           "Product details updated successfully.",
           "Product Updated"));
    }

    #endregion

    #region Change Product Price

    /// <summary>Changes a product's price and currency.</summary>
    [HttpPatch("{id:guid}/price")]
    [ProducesResponseType(
        typeof(ResourceOperationResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResourceOperationResponse>> ChangePrice(
        [FromRoute] Guid id,
        [FromBody] ChangeProductPriceRequest request,
        CancellationToken cancellationToken)
    {
        var productId = await Sender.Send(
            new ChangeProductPriceCommand(
                id,
                request.Price,
                request.Currency),
            cancellationToken);

        return Ok(new ResourceOperationResponse(
            productId,
            "Product price changed successfully.",
            "Price Updated"));
    }

    #endregion

    #region Activate Product

    /// <summary>Activates an existing product.</summary>
    [HttpPatch("{id:guid}/activate")]
    [ProducesResponseType(
        typeof(ResourceOperationResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResourceOperationResponse>> Activate(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var productId = await Sender.Send(
            new ActivateProductCommand(id),
            cancellationToken);

        return Ok(new ResourceOperationResponse(
            productId,
            "Product activated successfully.",
            "Product Activated"));
    }

    #endregion

    #region Deactivate Product

    /// <summary>Deactivates an existing product.</summary>
    [HttpPatch("{id:guid}/deactivate")]
    [ProducesResponseType(
        typeof(ResourceOperationResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResourceOperationResponse>> Deactivate(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var productId = await Sender.Send(
            new DeactivateProductCommand(id),
            cancellationToken);

        return Ok(new ResourceOperationResponse(
            productId,
            "Product deactivated successfully.",
            "Product Deactivated"));
    }

    #endregion

    #region Discontinue Product

    /// <summary>Discontinues an existing product.</summary>
    [HttpPatch("{id:guid}/discontinue")]
    [ProducesResponseType(
        typeof(ResourceOperationResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResourceOperationResponse>> Discontinue(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var productId = await Sender.Send(
            new DiscontinueProductCommand(id),
            cancellationToken);

        return Ok(new ResourceOperationResponse(
            productId,
            "Product discontinued successfully.",
            "Product Discontinued"));
    }

    #endregion
}
