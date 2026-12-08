using MediatR;
using Microsoft.AspNetCore.Authorization; 
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrimeTechAPI.Application.Features.Cart.AddToCart;       
using PrimeTechAPI.Application.Features.Cart.ClearCart;        
using PrimeTechAPI.Application.Features.Cart.RemoveFromCart;  
using PrimeTechAPI.Application.Features.Cart.UpdateCartItem;

namespace PrimeTechAPI.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize] 
public class CartController : ControllerBase
{
    private readonly IMediator _mediator;

    public CartController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("get-user-cart/{userId:int}")]
    public async Task<IActionResult> GetCart(int userId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetCartQuery(userId), cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("add-to-cart")]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPut("update-cart-item")]
    public async Task<IActionResult> UpdateCartItem([FromBody] UpdateCartItemCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("remove-from-cart/{userId:int}/item/{cartItemId:int}")]
    public async Task<IActionResult> RemoveFromCart(int userId, int cartItemId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new RemoveFromCartCommand(userId, cartItemId), cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("clear-cart/{userId:int}")]
    public async Task<IActionResult> ClearCart(int userId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ClearCartCommand(userId), cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}