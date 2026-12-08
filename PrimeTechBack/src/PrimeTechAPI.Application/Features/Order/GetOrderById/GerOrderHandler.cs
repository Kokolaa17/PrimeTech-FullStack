

using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;

namespace PrimeTechAPI.Application.Features.Order.GetOrderById;

public class GetOrderByIdHandler : IRequestHandler<GetOrderByIdQuery, ApiResponse<OrderDto>>
{
    private readonly IApplicationDbContext _context;

    public GetOrderByIdHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<OrderDto>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .Where(o => o.Id == request.Id)
            .Select(o => new OrderDto(
                o.Id,
                o.UserId,
                o.Status,
                o.PaymentMethod,
                o.TotalAmount,
                o.CreatedAt,
                o.OrderItems.Select(oi => new OrderItemDto(
                    oi.ProductId,
                    oi.Product.Name,
                    oi.Quantity,
                    oi.Price,
                    oi.Price * oi.Quantity
                )).ToList()
            ))
            .FirstOrDefaultAsync(cancellationToken);

        if (order is null)
            return ApiResponse<OrderDto>.Fail($"Order with ID {request.Id} not found.");

        return ApiResponse<OrderDto>.Ok(order, "Order retrieved successfully.");
    }
}
