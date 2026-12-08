using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;

namespace PrimeTechAPI.Application.Features.Cart.RemoveFromCart;

public class RemoveFromCartHandler : IRequestHandler<RemoveFromCartCommand, ApiResponse<bool>>
{
    private readonly IApplicationDbContext _context;

    public RemoveFromCartHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<bool>> Handle(RemoveFromCartCommand request, CancellationToken cancellationToken)
    {
        var cart = await _context.Carts
            .Include(c => c.CartItems)
            .FirstOrDefaultAsync(c => c.UserId == request.UserId, cancellationToken);

        if (cart is null)
            return ApiResponse<bool>.Fail("Cart not found");

        var item = cart.CartItems.FirstOrDefault(ci => ci.Id == request.CartItemId);
        if (item is null)
            return ApiResponse<bool>.Fail("Cart item not found");

        _context.CartItems.Remove(item);
        await _context.SaveChangesAsync(cancellationToken);

        return ApiResponse<bool>.Ok(true, "Item removed from cart");
    }
}