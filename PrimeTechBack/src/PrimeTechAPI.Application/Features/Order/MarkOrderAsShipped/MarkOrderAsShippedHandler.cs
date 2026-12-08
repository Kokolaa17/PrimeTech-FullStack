using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Domain.Enums;

namespace PrimeTechAPI.Application.Features.Order.MarkOrderAsShipped;

public class MarkOrderAsShippedHandler : IRequestHandler<MarkOrderAsShippedCommand, ApiResponse<bool>>
{
    private readonly IApplicationDbContext _context;

    public MarkOrderAsShippedHandler(IApplicationDbContext context) => _context = context;

    public async Task<ApiResponse<bool>> Handle(
        MarkOrderAsShippedCommand request,
        CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        if (order is null)
            return ApiResponse<bool>.Fail("Order not found.");

        // ბარათით გადახდისას უნდა იყოს PAID, ქეშის დროს დასაშვებია PENDING
        bool isValidFlow = order.Status == OrderStatus.PAID ||
                           (order.Status == OrderStatus.PENDING && order.PaymentMethod == PaymentMethod.CASH);

        if (!isValidFlow)
            return ApiResponse<bool>.Fail("Order cannot be shipped. It must be Paid, or Pending with Cash payment.");

        order.MarkAsShipped();

        await _context.SaveChangesAsync(cancellationToken);
        return ApiResponse<bool>.Ok(true, "Order marked as shipped.");
    }
}