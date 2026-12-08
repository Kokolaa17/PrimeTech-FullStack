using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Domain.Enums;

namespace PrimeTechAPI.Application.Features.Order.MarkOrderAsPaid;

public class MarkOrderAsPaidHandler : IRequestHandler<MarkOrderAsPaidCommand, ApiResponse<bool>>
{
    private readonly IApplicationDbContext _context;

    public MarkOrderAsPaidHandler(IApplicationDbContext context) => _context = context;

    public async Task<ApiResponse<bool>> Handle(
        MarkOrderAsPaidCommand request,
        CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        if (order is null)
            return ApiResponse<bool>.Fail("Order not found.");

        if (order.PaymentMethod == PaymentMethod.CASH && order.Status != OrderStatus.DELIVERED)
            return ApiResponse<bool>.Fail("Cash orders can only be marked as paid after they are delivered.");

        if (order.PaymentMethod != PaymentMethod.CASH && order.Status != OrderStatus.PENDING)
            return ApiResponse<bool>.Fail("Online payment confirmation is only valid for pending orders.");

        order.MarkAsPaid();

        await _context.SaveChangesAsync(cancellationToken);
        return ApiResponse<bool>.Ok(true, "Order marked as paid.");
    }
}