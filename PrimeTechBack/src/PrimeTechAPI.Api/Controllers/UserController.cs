using MediatR;
using Microsoft.AspNetCore.Authorization; 
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Application.Features.User.ChangeUserRole;
using PrimeTechAPI.Application.Features.User.DepositBalance;
using PrimeTechAPI.Application.Features.User.UpdateUser;
using PrimeTechAPI.Application.Features.User.GetAllUsers;   
using PrimeTechAPI.Application.Features.User.GetUserById;   
using PrimeTechAPI.Application.Features.User.DeleteUser;    

namespace PrimeTechAPI.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize] 
public class UserController : ControllerBase
{
    private readonly IMediator _mediator;

    private const string AdminRole = "ADMIN";

    public UserController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("get-all-users")]
    [Authorize(Roles = AdminRole)] 
    public async Task<ActionResult<ApiResponse<List<PrimeTechAPI.Domain.Entities.User>>>> GetAllUsers(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAllUsersQuery(), cancellationToken);
        if (result == null || !result.Success)
        {
            return NotFound("No users found");
        }
        return Ok(result);
    }

    // SHARED AUTHORIZED (მომხმარებელი თავისას, ან ადმინი ყველასას)
    [HttpGet("get-user-by-id/{id:int}")]
    public async Task<ActionResult<ApiResponse<PrimeTechAPI.Domain.Entities.User>>> GetUserById(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetUserByIdQuery(id), cancellationToken);
        if (result == null || !result.Success)
        {
            return NotFound("User not found");
        }
        return Ok(result);
    }

    [HttpPut("change-user-role")]
    [Authorize(Roles = AdminRole)] 
    public async Task<ActionResult<ApiResponse<string>>> ChangeUserRole([FromBody] ChangeUserRoleCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        if (result == null || !result.Success)
        {
            return BadRequest(result ?? ApiResponse<string>.Fail("Failed to change user role"));
        }
        return Ok(result);
    }

    [HttpPut("update-user/{id:int}")]
    public async Task<ActionResult<ApiResponse<string>>> UpdateUser(int id, [FromBody] UpdateUserCommand command, CancellationToken cancellationToken)
    {
        var updateCommand = command with { Id = id };

        var result = await _mediator.Send(updateCommand, cancellationToken);
        if (result == null || !result.Success)
        {
            return BadRequest(result ?? ApiResponse<string>.Fail("Failed to update user"));
        }
        return Ok(result);
    }

    [HttpPut("deposit-user-balance/{id:int}")]
    public async Task<ActionResult<ApiResponse<string>>> DepositBalance(int id, [FromQuery] decimal amount, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DepositBalanceCommand(id, amount), cancellationToken);
        if (result == null || !result.Success)
        {
            return NotFound(result ?? ApiResponse<string>.Fail("User not found or transaction failed"));
        }
        return Ok(result);
    }

    [HttpDelete("delete-user/{id:int}")]
    [Authorize(Roles = AdminRole)] 
    public async Task<ActionResult<ApiResponse<string>>> DeleteUser(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DeleteUserCommand(id), cancellationToken);
        if (result == null || !result.Success)
        {
            return NotFound(result ?? ApiResponse<string>.Fail("User not found"));
        }
        return Ok(result);
    }
}