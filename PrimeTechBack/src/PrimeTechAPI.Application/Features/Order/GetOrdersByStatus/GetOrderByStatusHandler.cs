using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Order.GetOrdersByStatus;

public class GetOrderByStatusHandler
    : IRequestHandler<GetOrderByStatusQuery, ApiResponse<List<OrderDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetOrderByStatusHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<List<OrderDto>>> Handle(
        GetOrderByStatusQuery request,
        CancellationToken cancellationToken)
    {
        var orders = await _context.Orders
            .Where(o => o.Status == request.Status)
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
            .ToListAsync(cancellationToken);

        if (!orders.Any())
            return ApiResponse<List<OrderDto>>
                .Fail($"No orders found with status {request.Status}.");

        return ApiResponse<List<OrderDto>>
            .Ok(orders, "Orders retrieved successfully.");
    }
}
