using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrimeTechAPI.Application.Features.Order.CancelOrder;
using PrimeTechAPI.Application.Features.Order.MarkAsFinished;
using PrimeTechAPI.Application.Features.Order.MarkOrderAsDelivered;
using PrimeTechAPI.Application.Features.Order.MarkOrderAsPaid;
using PrimeTechAPI.Application.Features.Order.MarkOrderAsShipped;

namespace PrimeTechAPI.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrderManagmentController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrderManagmentController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPatch("{id}/pay")]
    public async Task<IActionResult> MarkAsPaid(int id)
    {
        var adminId = GetCurrentUserId();
        var result = await _mediator.Send(new MarkOrderAsPaidCommand(id, adminId));
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPatch("{id}/ship")]
    public async Task<IActionResult> MarkAsShipped(int id)
    {
        var adminId = GetCurrentUserId();
        var result = await _mediator.Send(new MarkOrderAsShippedCommand(id, adminId));
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPatch("{id}/deliver")]
    public async Task<IActionResult> MarkAsDelivered(int id)
    {
        var adminId = GetCurrentUserId();
        var result = await _mediator.Send(new MarkOrderAsDeliveredCommand(id, adminId));
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPatch("{id:int}/finish")]
    public async Task<IActionResult> MarkAsFinished(int id)
    {
        var result = await _mediator.Send(new MarkOrderAsFinishedCommand(id));

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [Authorize]
    [HttpPatch("{id}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var allClaims = User.Claims.Select(c => $"{c.Type}={c.Value}").ToList();
        Console.WriteLine("=== CLAIMS: " + string.Join(", ", allClaims));
        Console.WriteLine("=== IsAdmin: " + (User.IsInRole("ADMIN") || User.IsInRole("MANAGER")));

        var requesterId = GetCurrentUserId();
        Console.WriteLine("=== RequesterId: " + requesterId);

        var isAdmin = User.IsInRole("ADMIN") || User.IsInRole("MANAGER");
        var result = await _mediator.Send(new CancelOrderCommand(id, requesterId, isAdmin));

        Console.WriteLine("=== Result: " + result.Success + " | " + result.Message);

        return result.Success ? Ok(result) : BadRequest(result);
    }

    private int GetCurrentUserId()
    {
        var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)
                    ?? User.FindFirst("userId")
                    ?? User.FindFirst("sub");

        return claim is not null ? int.Parse(claim.Value) : 0;
    }
}
