using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrimeTechAPI.Application.Features.Analytics;

namespace PrimeTechAPI.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AnalyticsController : ControllerBase
{
    private readonly IMediator _mediator;
    public AnalyticsController(IMediator mediator) => _mediator = mediator;


    [HttpGet("get-analytics")]
    [Authorize(Roles = "ADMIN,MANAGER")]
    public async Task<IActionResult> Get()
    {
        var result = await _mediator.Send(new GetAnalyticsQuery());
        return result.Success ? Ok(result) : BadRequest(result);
    }
}
