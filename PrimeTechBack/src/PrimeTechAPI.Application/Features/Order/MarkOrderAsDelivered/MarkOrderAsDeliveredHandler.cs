using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Domain.Enums;

namespace PrimeTechAPI.Application.Features.Order.MarkOrderAsDelivered;

public class MarkOrderAsDeliveredHandler : IRequestHandler<MarkOrderAsDeliveredCommand, ApiResponse<bool>>
{
    private readonly IApplicationDbContext _context;

    public MarkOrderAsDeliveredHandler(IApplicationDbContext context) => _context = context;

    public async Task<ApiResponse<bool>> Handle(
        MarkOrderAsDeliveredCommand request,
        CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        if (order is null)
            return ApiResponse<bool>.Fail("Order not found.");

        if (order.Status != OrderStatus.SHIPPED)
            return ApiResponse<bool>.Fail("Only SHIPPED orders can be marked as delivered.");

        order.MarkAsDelivered();

        await _context.SaveChangesAsync(cancellationToken);
        return ApiResponse<bool>.Ok(true, "Order marked as delivered.");
    }
}