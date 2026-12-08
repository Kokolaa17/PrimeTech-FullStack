using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Application.Features.Cart.ClearCart;

public class ClearCartHandler : IRequestHandler<ClearCartCommand, ApiResponse<bool>>
{
    private readonly IApplicationDbContext _context;

    public ClearCartHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<bool>> Handle(ClearCartCommand request, CancellationToken cancellationToken)
    {
        var cart = await _context.Carts
            .Include(c => c.CartItems)
            .FirstOrDefaultAsync(c => c.UserId == request.UserId, cancellationToken);

        if (cart is null)
            return ApiResponse<bool>.Fail("Cart not found");

        if (!cart.CartItems.Any())
            return ApiResponse<bool>.Ok(true, "Cart is already empty");

        _context.CartItems.RemoveRange(cart.CartItems);
        await _context.SaveChangesAsync(cancellationToken);

        return ApiResponse<bool>.Ok(true, "Cart cleared successfully");
    }
}