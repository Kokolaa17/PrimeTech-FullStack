using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrimeTechAPI.Application.Features.Order.ChangeOrderStatus;
using PrimeTechAPI.Application.Features.Order.CheckOutOrder;
using PrimeTechAPI.Application.Features.Order.CreateOrder;
using PrimeTechAPI.Application.Features.Order.GetAllOrders;
using PrimeTechAPI.Application.Features.Order.GetOrderById;
using PrimeTechAPI.Application.Features.Order.GetOrdersByStatus;
using PrimeTechAPI.Domain.Enums;

namespace PrimeTechAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrderController : ControllerBase
{
    private readonly IMediator _mediator;
    private const string AdminOrManager = "ADMIN,MANAGER";

    public OrderController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("get-all-orders")]
    [Authorize(Roles = AdminOrManager)]
    public async Task<IActionResult> GetAll(
       [FromQuery] int page = 1,
       [FromQuery] int pageSize = 20,
       CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetAllOrdersQuery(page, pageSize), cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet("get-order-by-id/{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetOrderByIdQuery(id), cancellationToken);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpGet("get-order-by/{status:int}")]
    [Authorize(Roles = AdminOrManager)]
    public async Task<IActionResult> GetByStatus(int status, CancellationToken cancellationToken)
    {
        var orderStatus = (OrderStatus)status;
        var result = await _mediator.Send(new GetOrderByStatusQuery(orderStatus), cancellationToken);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout([FromBody] CheckoutOrderCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("create-order")]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }


    [HttpPatch("change-order-status")]
    [Authorize(Roles = AdminOrManager)]
    public async Task<IActionResult> ChangeStatus([FromBody] ChangeOrderStatusCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }   
}