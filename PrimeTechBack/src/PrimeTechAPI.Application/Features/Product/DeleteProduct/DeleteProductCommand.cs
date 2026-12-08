using MediatR;
using PrimeTechAPI.Application.Common;

namespace PrimeTechAPI.Application.Features.Product.DeleteProduct;

public record DeleteProductCommand(int Id) : IRequest<ApiResponse<string>>;

