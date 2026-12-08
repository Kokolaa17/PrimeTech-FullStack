using MediatR;
using Microsoft.AspNetCore.Authorization; // 1. დაემატა ავტორიზაციისთვის
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrimeTechAPI.Application.Features.ShippingAddress.AddShippingAddress;
using PrimeTechAPI.Application.Features.ShippingAddress.DeleteShippingAddress;
using PrimeTechAPI.Application.Features.ShippingAddress.GetUserAddresses;

namespace PrimeTechAPI.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize] 
public class ShippingAddressController : ControllerBase
{
    private readonly IMediator _mediator;

    public ShippingAddressController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("get-user-addresses/{userId:int}")] 
    public async Task<IActionResult> GetUserAddresses(int userId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetUserAddressesQuery(userId), cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("create-address")]
    public async Task<IActionResult> AddAddress([FromBody] AddShippingAddressCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("delete-address/{addressId:int}")]
    public async Task<IActionResult> DeleteAddress(int addressId, [FromQuery] int userId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DeleteShippingAddressCommand(addressId, userId), cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}