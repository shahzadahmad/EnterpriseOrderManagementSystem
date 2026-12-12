using EnterpriseOrderManagementSystem.Api.Contracts.Mappings;
using EnterpriseOrderManagementSystem.Api.Contracts.Requests.Payments;
using EnterpriseOrderManagementSystem.Api.Contracts.Responses.Common;
using EnterpriseOrderManagementSystem.Api.Contracts.Responses.Payments;
using EnterpriseOrderManagementSystem.API.Contracts.Common;
using EnterpriseOrderManagementSystem.Application.Common.Models;
using EnterpriseOrderManagementSystem.Application.DTOs.Payments;
using EnterpriseOrderManagementSystem.Application.Features.Payments.Commands;
using EnterpriseOrderManagementSystem.Application.Features.Payments.Queries;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseOrderManagementSystem.API.Controllers;

[Route("api/[controller]")]
public sealed class PaymentsController : BaseApiController
{
    public PaymentsController(MediatR.ISender sender)
        : base(sender)
    {
    }

    #region Create Payment

    /// <summary>
    /// Creates a payment for an existing order.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(
        typeof(ResourceCreatedResponse),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResourceCreatedResponse>> Create(
        [FromBody] CreatePaymentRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreatePaymentCommand(
                request.OrderId,
                request.Amount,
                request.Currency,
                request.PaymentMethod,
                request.PaymentProvider);

        var paymentId = await Sender.Send(command, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = paymentId },
            new ResourceCreatedResponse(paymentId));
    }

    #endregion

    #region Get Payment By Id

    /// <summary>
    /// Retrieves a payment including its transactions.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(
        typeof(PaymentResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PaymentResponse>> GetById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var payment = await Sender.Send(
            new GetPaymentByIdQuery(id),
            cancellationToken);

        if (payment is null)
        {
            return NotFound();
        }

        return Ok(payment.ToResponse());
    }

    #endregion

    #region Get Payments

    /// <summary>
    /// Retrieves payments using pagination.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(
        typeof(PagedResponse<PaymentSummaryResponse>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponse<PaymentSummaryResponse>>> GetAll(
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
            new GetPaymentsQuery(request),
            cancellationToken);

        return Ok(result.ToPagedResponse(x => x.ToSummaryResponse()));
    }

    #endregion

    #region Authorize Payment

    /// <summary>
    /// Authorizes a payment through the configured payment gateway.
    /// </summary>
    [HttpPost("{id:guid}/authorize")]
    [ProducesResponseType(
        typeof(ResourceOperationResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]    
    public async Task<ActionResult<ResourceOperationResponse>> Authorize(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var paymentId = await Sender.Send(
            new AuthorizePaymentCommand(id),
            cancellationToken);
        
        return Ok(new ResourceOperationResponse(
            paymentId,
            "Payment authorization processed successfully.",
            "Authorized"));
    }

    #endregion

    #region Capture Payment

    /// <summary>
    /// Captures an authorized payment through the payment gateway.
    /// </summary>
    [HttpPost("{id:guid}/capture")]
    [ProducesResponseType(
        typeof(ResourceOperationResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResourceOperationResponse>> Capture(    
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var paymentId = await Sender.Send(
            new CapturePaymentCommand(id),
            cancellationToken);
        
        return Ok(new ResourceOperationResponse(
            paymentId,
            "Payment capture processed successfully.",
            "Captured"));
    }

    #endregion

    #region Refund Payment

    /// <summary>
    /// Refunds all or part of a captured payment.
    /// </summary>
    [HttpPost("{id:guid}/refund")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResourceOperationResponse>> Refund(    
        [FromRoute] Guid id,
        [FromBody] RefundPaymentRequest request,
        CancellationToken cancellationToken)
    {
        var paymentId = await Sender.Send(
            new RefundPaymentCommand(
                id,
                request.RefundAmount,
                request.Reason),
            cancellationToken);        

        return Ok(new ResourceOperationResponse(
            paymentId,
            "Payment refund processed successfully.",
            "Refunded"));
    }

    #endregion

    #region Cancel Payment

    /// <summary>
    /// Cancels a payment with a reason.
    /// </summary>
    [HttpPatch("{id:guid}/cancel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResourceOperationResponse>> Cancel(    
        [FromRoute] Guid id,
        [FromBody] CancelPaymentRequest request,
        CancellationToken cancellationToken)
    {
        var paymentId = await Sender.Send(
            new CancelPaymentCommand(id, request.Reason),
            cancellationToken);        

        return Ok(new ResourceOperationResponse(
            paymentId,
            "Payment cancelled processed successfully.",
            "Cancelled"));
    }

    #endregion
}