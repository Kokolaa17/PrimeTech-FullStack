using MediatR;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Domain.Enums;

namespace PrimeTechAPI.Application.Features.Order.ChangeOrderStatus;

public record ChangeOrderStatusCommand(
    int Id,
    OrderStatus NewStatus
) : IRequest<ApiResponse<string>>;