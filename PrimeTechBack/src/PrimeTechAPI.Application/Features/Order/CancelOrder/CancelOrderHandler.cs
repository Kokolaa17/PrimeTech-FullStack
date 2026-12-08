using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Domain.Enums;

namespace PrimeTechAPI.Application.Features.Order.CancelOrder;

public class CancelOrderHandler : IRequestHandler<CancelOrderCommand, ApiResponse<bool>>
{
    private readonly IApplicationDbContext _context;

    public CancelOrderHandler(IApplicationDbContext context) => _context = context;

    public async Task<ApiResponse<bool>> Handle(
        CancelOrderCommand request,
        CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Include(o => o.User)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        if (order is null)
            return ApiResponse<bool>.Fail("Order not found.");

        if (!request.IsAdmin && order.UserId != request.RequesterId)
            return ApiResponse<bool>.Fail("Access denied.");

        if (order.Status == OrderStatus.PAID && order.PaymentMethod == PaymentMethod.CASH)
        {
            return ApiResponse<bool>.Fail("Cannot cancel a cash order that has already been paid and delivered.");
        }

        if (order.Status == OrderStatus.SHIPPED || order.Status == OrderStatus.DELIVERED)
            return ApiResponse<bool>.Fail("Cannot cancel an order that has already been shipped or delivered.");

        if (order.Status == OrderStatus.FINISHED)
            return ApiResponse<bool>.Fail("Cannot cancel an order that is already finished.");

        if (order.Status == OrderStatus.CANCELED)
            return ApiResponse<bool>.Fail("Order is already canceled.");

        foreach (var item in order.OrderItems)
            item.Product.ChangeStock(item.Product.Stock + item.Quantity);

        if (order.Status == OrderStatus.PAID && order.PaymentMethod != PaymentMethod.CASH)
        {
            order.User.RefundBalance(order.TotalAmount);
        }

        order.Cancel();

        await _context.SaveChangesAsync(cancellationToken);
        return ApiResponse<bool>.Ok(true, "Order canceled successfully.");
    }
}