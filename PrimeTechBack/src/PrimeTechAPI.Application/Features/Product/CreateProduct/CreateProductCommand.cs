
using MediatR;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Domain.Enums;

namespace PrimeTechAPI.Application.Features.Products.CreateProduct;

public record CreateProductCommand( string name, string description, decimal price, int categoryId, int stock, List<string> images, int warrantyMonths, int brandId) : IRequest<ApiResponse<int>>;

