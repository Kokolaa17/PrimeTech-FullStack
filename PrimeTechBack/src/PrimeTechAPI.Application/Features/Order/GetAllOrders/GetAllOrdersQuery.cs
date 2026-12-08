using MediatR;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Domain.Enums;


namespace PrimeTechAPI.Application.Features.Order.GetAllOrders;

public record GetAllOrdersQuery(
    int Page = 1,
    int PageSize = 20,
    OrderStatus? StatusFilter = null
) : IRequest<ApiResponse<PaginatedOrdersDto>>;