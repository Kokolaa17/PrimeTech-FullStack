
using MediatR;
using PrimeTechAPI.Application.Common;

namespace PrimeTechAPI.Application.Features.Order.GetOrderById;

public record GetOrderByIdQuery(int Id) : IRequest<ApiResponse<OrderDto>>;

