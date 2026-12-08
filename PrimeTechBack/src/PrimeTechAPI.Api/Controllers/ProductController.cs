using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrimeTechAPI.Application.Features.Product.AddProductReview;
using PrimeTechAPI.Application.Features.Product.DeleteProduct;
using PrimeTechAPI.Application.Features.Product.GetAllProducts;
using PrimeTechAPI.Application.Features.Product.GetProductByCategory;
using PrimeTechAPI.Application.Features.Product.GetProductById;
using PrimeTechAPI.Application.Features.Product.UpdateProduct;
using PrimeTechAPI.Application.Features.Products.CreateProduct;
using PrimeTechAPI.Application.Features.RemoveProductReview;
using System.Security.Claims;

namespace PrimeTechAPI.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly IMediator _mediator;
    private const string AdminOrManager = "ADMIN,MANAGER";

    public ProductController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // Public
    [HttpGet("get-all-products")]
    public async Task<IActionResult> GetAllProducts(
    [FromQuery] string? search = null,
    [FromQuery] int? categoryId = null,
    [FromQuery] int? brandId = null,
    [FromQuery] decimal? minPrice = null,
    [FromQuery] decimal? maxPrice = null,
    [FromQuery] bool? inStock = null,
    [FromQuery] double? minRating = null,
    [FromQuery] string? sortBy = null,
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 20,
    CancellationToken cancellationToken = default) 
    {
        var query = new GetAllProductsQuery(
            search, categoryId, brandId,
            minPrice, maxPrice, inStock,
            minRating, sortBy, page, pageSize);

        var response = await _mediator.Send(query, cancellationToken);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpGet("get-product-by-id/{id:int}")] 
    public async Task<IActionResult> GetProductById(int id, CancellationToken cancellationToken)
    {
        var query = new GetProductByIdQuery(id);
        var response = await _mediator.Send(query, cancellationToken);
        return response.Success ? Ok(response) : NotFound(response);
    }

    [HttpGet("get-product-by-category/{categoryId:int}")]
    public async Task<IActionResult> GetProductByCategory(int categoryId, CancellationToken cancellationToken)
    {
        var query = new GetProductByCategoryQuery(categoryId);
        var response = await _mediator.Send(query, cancellationToken);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpPost("create-product")]
    [Authorize(Roles = AdminOrManager)]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductCommand command, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(command, cancellationToken);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpPost("add-product-review/{productId:int}")]
    [Authorize]
    public async Task<IActionResult> AddReview(
    int productId,
    [FromBody] AddReviewRequest request,
    CancellationToken cancellationToken)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var userName = User.FindFirstValue(ClaimTypes.Name)
                     ?? User.FindFirstValue(ClaimTypes.Email);

        if (string.IsNullOrEmpty(userIdStr) || string.IsNullOrEmpty(userName))
            return Unauthorized();

        var command = new AddReviewCommand(
            productId,
            int.Parse(userIdStr),
            userName,
            request.Comment,
            request.Rating);

        var result = await _mediator.Send(command, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPut("update-product/{id:int}")]
    [Authorize(Roles = AdminOrManager)]
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var updatedCommand = command with { Id = id };
        var response = await _mediator.Send(updatedCommand, cancellationToken);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpDelete("remove-product-{productId:int}/review/{reviewId:int}")]
    [Authorize]
    public async Task<IActionResult> RemoveReview(
    int productId,
    int reviewId,
    CancellationToken cancellationToken)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr)) return Unauthorized();

        var command = new RemoveReviewCommand(productId, reviewId, int.Parse(userIdStr));
        var result = await _mediator.Send(command, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("delete-product/{id:int}")]
    [Authorize(Roles = AdminOrManager)]
    public async Task<IActionResult> DeleteProduct(int id, CancellationToken cancellationToken)
    {
        var command = new DeleteProductCommand(id);
        var response = await _mediator.Send(command, cancellationToken);
        return response.Success ? Ok(response) : BadRequest(response);
    }
}

public record AddReviewRequest(string Comment, int Rating);