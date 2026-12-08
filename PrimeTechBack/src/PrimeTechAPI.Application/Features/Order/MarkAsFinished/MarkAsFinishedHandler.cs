using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Application.Features.Order.MarkAsFinished;
using PrimeTechAPI.Domain.Enums;

namespace PrimeTechAPI.Application.Features.Order.MarkOrderAsFinished;

public class MarkOrderAsFinishedHandler : IRequestHandler<MarkOrderAsFinishedCommand, ApiResponse<bool>>
{
    private readonly IApplicationDbContext _context;

    public MarkOrderAsFinishedHandler(IApplicationDbContext context) => _context = context;

    public async Task<ApiResponse<bool>> Handle(
        MarkOrderAsFinishedCommand request,
        CancellationToken cancellationToken)
    {
        // აუცილებელია Include პროდუქტების გაყიდვების დასარეზერვებლად
        var order = await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        if (order is null)
            return ApiResponse<bool>.Fail("Order not found.");

        // ფლოუს შემოწმება:
        // ბარათი (CARD) -> უნდა იყოს DELIVERED სტატუსში
        // ქეში (CASH) -> უნდა იყოს PAID სტატუსში
        bool isValidForFinish = (order.PaymentMethod != PaymentMethod.CASH && order.Status == OrderStatus.DELIVERED) ||
                                (order.PaymentMethod == PaymentMethod.CASH && order.Status == OrderStatus.PAID);

        if (!isValidForFinish)
        {
            return ApiResponse<bool>.Fail(order.PaymentMethod == PaymentMethod.CASH
                ? "Cash orders must be marked as PAID before finishing."
                : "Online orders must be DELIVERED before finishing.");
        }

        // 💥 აი აქ იცვლება ყველა სტატისტიკა და რეგისტრირდება გაყიდვები ბოლო ეტაპზე!
        foreach (var item in order.OrderItems)
        {
            item.Product.RegisterSale(item.Quantity, item.Price);
        }

        order.MarkAsFinished();

        await _context.SaveChangesAsync(cancellationToken);
        return ApiResponse<bool>.Ok(true, "Order has been successfully finished and sales statistics updated.");
    }
}