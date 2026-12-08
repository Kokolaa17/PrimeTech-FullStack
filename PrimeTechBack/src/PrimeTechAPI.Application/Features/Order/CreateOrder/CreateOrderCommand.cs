
using MediatR;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Domain.Entities;
using PrimeTechAPI.Domain.Enums;

namespace PrimeTechAPI.Application.Features.Order.CreateOrder;

public record CreateOrderCommand(
    int UserId,
    int ShippingAddressId,
    PaymentMethod PaymentMethod,
    List<CreateOrderCommand.OrderItemRequest> Items
) : IRequest<ApiResponse<string>>
{
    public record OrderItemRequest(
        int ProductId,
        int Quantity
    );
}

