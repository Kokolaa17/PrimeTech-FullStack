using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Application.Features.User.GetUserById;
using System.Linq;

namespace PrimeTechAPI.Application.Features.User.GetAllUsers;

public class GetAllUsersHandler
    : IRequestHandler<GetAllUsersQuery, ApiResponse<List<UserDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetAllUsersHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<ApiResponse<List<UserDto>>> Handle(
        GetAllUsersQuery request,
        CancellationToken cancellationToken)
    {
        var users = await _context.Users
            .Include(u => u.Orders)
                .ThenInclude(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
            .ToListAsync(cancellationToken);

        var dtos = users.Select(user => new UserDto(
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

           user.Orders.Select(o => new PrimeTechAPI.Application.Features.User.GetUserById.OrderDto(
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
        )).ToList();

        return ApiResponse<List<UserDto>>.Ok(dtos);
    }
}