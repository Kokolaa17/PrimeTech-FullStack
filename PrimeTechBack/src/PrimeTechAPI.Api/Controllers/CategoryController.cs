using MediatR;
using Microsoft.AspNetCore.Authorization; // 1. Added for role protection
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrimeTechAPI.Application.Features.Category.CreateCategory;
using PrimeTechAPI.Application.Features.Category.DeleteCategory;
using PrimeTechAPI.Application.Features.Category.GetAllCategories;
using PrimeTechAPI.Application.Features.Category.UpdateCategory;

namespace PrimeTechAPI.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoryController : ControllerBase
{
    private readonly IMediator _mediator;
    private const string AdminOrManager = "ADMIN,MANAGER";

    public CategoryController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("get-all-categories")]
    public async Task<IActionResult> GetAllCategories(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAllCategoriesQuery(), cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost ("create-category")]
    [Authorize(Roles = AdminOrManager)]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPut("update-category/{id:int}")]
    [Authorize(Roles = AdminOrManager)]
    public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
        {
            return BadRequest("Invalid Id! Route ID mismatch with body ID.");
        }

        var result = await _mediator.Send(command, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("delete-category/{id:int}")]
    [Authorize(Roles = AdminOrManager)]
    public async Task<IActionResult> DeleteCategory(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DeleteCategoryCommand(id), cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}