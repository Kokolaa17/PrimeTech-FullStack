using MediatR;
using PrimeTechAPI.Application.Common;

namespace PrimeTechAPI.Application.Features.Product.UpdateProduct;

public record UpdateProductCommand(
    int Id,
    string? Name,
    string? Description,
    decimal? Price,
    int? Stock,
    int? CategoryId,
    int? BrandId,
    int? WarrantyMonths,
    List<string>? Images) : IRequest<ApiResponse<string>>;