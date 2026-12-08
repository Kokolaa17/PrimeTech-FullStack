
using MediatR;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Domain.Entities;

namespace PrimeTechAPI.Application.Features.Product.GetProductById;

public record GetProductByIdQuery(int id) : IRequest<ApiResponse<GetProductByIdDto>>;
