using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;

namespace PrimeTechAPI.Application.Features.User.GetUserById;

public class GetUserByIdHandler
    : IRequestHandler<GetUserByIdQuery, ApiResponse<UserDto>> // Handles single query, returns single DTO
{
    private readonly IApplicationDbContext _context;

    public GetUserByIdHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<UserDto>> Handle(
        GetUserByIdQuery request,
        CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .Include(u => u.Orders)
                .ThenInclude(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);

        if (user == null)
            return ApiResponse<UserDto>.Fail("User not found");

        var dto = new UserDto(
            user.Id,
            user.Name,
            user.LastName,
            user.Email,
            user.AvatarUrl,
            user.Balance,
            user.TotalSpent,
            user.PurchaseCount,
            user.PurchasesBeforeDiscount,
            user.IsVerified,
            user.Role,

            user.Orders.Select(o => new OrderDto(
                o.Id,
                o.UserId,
                o.Status,
                o.PaymentMethod,
                o.TotalAmount,
                o.CreatedAt,

                o.OrderItems.Select(i => new OrderItemDto(
                    i.ProductId,
                    i.Product.Name,
                    i.Quantity,
                    i.Price,
                    i.Quantity * i.Price
                )).ToList()
            )).ToList()
        );

        return ApiResponse<UserDto>.Ok(dto);
    }
}