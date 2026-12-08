using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Domain.Entities;

namespace PrimeTechAPI.Application.Features.Order.GetAllOrders;

public class GetAllOrdersHandler : IRequestHandler<GetAllOrdersQuery, ApiResponse<PaginatedOrdersDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllOrdersHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<PaginatedOrdersDto>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Orders.AsQueryable();

        if (request.StatusFilter.HasValue)
            query = query.Where(o => o.Status == request.StatusFilter.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(o => o.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(o => new OrderSummaryDto(
                o.Id,
                o.UserId,
                o.User.Name + " " + o.User.LastName,
                o.Status,
                o.PaymentMethod,
                o.TotalAmount,
                o.OrderItems.Sum(oi => oi.Quantity),
                o.CreatedAt
            ))
            .ToListAsync(cancellationToken);

        var dto = new PaginatedOrdersDto(
            Items: items,
            TotalCount: totalCount,
            Page: request.Page,
            PageSize: request.PageSize,
            TotalPages: (int)Math.Ceiling((double)totalCount / request.PageSize)
        );

        return ApiResponse<PaginatedOrdersDto>.Ok(dto, "Orders retrieved successfully.");
    }
}
