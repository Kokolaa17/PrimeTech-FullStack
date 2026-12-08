using MediatR;
using Microsoft.AspNetCore.Authorization; 
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Application.Features.Brand.CreateBrand;
using PrimeTechAPI.Application.Features.Brand.DeleteBrand;
using PrimeTechAPI.Application.Features.Brand.GetAllBrands;
using PrimeTechAPI.Application.Features.Brand.UpdateBrand;
using PrimeTechAPI.Domain.Enums;                            

namespace PrimeTechAPI.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BrandController : ControllerBase
{
    private readonly IMediator _mediator;
    private const string AdminOrManager = "ADMIN,MANAGER";

    public BrandController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("get-all-brands")]
    public async Task<ActionResult<ApiResponse<IEnumerable<object>>>> GetAllBrands(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAllBrandsQuery(), cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("create-brand")]
    [Authorize(Roles = AdminOrManager)] 
    public async Task<ActionResult<ApiResponse<string>>> CreateBrand([FromBody] CreateBrandCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPut("update-brand/{id:int}")]
    [Authorize(Roles = AdminOrManager)] 
    public async Task<ActionResult<ApiResponse<string>>> Update(int id, [FromBody] UpdateBrandCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
        {
            return BadRequest(ApiResponse<string>.Fail("ID mismatch between URL and body."));
        }

        var result = await _mediator.Send(command, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("delete-brand/{id:int}")]
    [Authorize(Roles = AdminOrManager)] 
    public async Task<ActionResult<ApiResponse<string>>> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DeleteBrandCommand(id), cancellationToken);
        return result.Success ? Ok(result) : NotFound(result);
    }
}