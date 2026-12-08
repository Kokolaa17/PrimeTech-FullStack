using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Domain.Entities;
public class GetCartHandler : IRequestHandler<GetCartQuery, ApiResponse<CartDto>>
{
    private readonly IApplicationDbContext _context;

    public GetCartHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<CartDto>> Handle(GetCartQuery request, CancellationToken cancellationToken)
    {
        var cart = await _context.Carts
            .Where(c => c.UserId == request.UserId)
            .Select(c => new CartDto(
                c.Id,
                c.UserId,
                c.CartItems.Select(ci => new CartItemDto(
                    ci.Id,
                    ci.ProductId,
                    ci.Product.Name,
                    ci.Product.Images.FirstOrDefault() ?? string.Empty,
                    ci.Product.Price,
                    ci.Product.OldPrice,
                    ci.Quantity,
                    ci.Product.Price * ci.Quantity
                )).ToList(),
                c.CartItems.Sum(ci => ci.Quantity),
                c.CartItems.Sum(ci => ci.Product.Price * ci.Quantity)
            ))
            .FirstOrDefaultAsync(cancellationToken);

        if (cart is null)
            return ApiResponse<CartDto>.Fail("Cart not found");

        return ApiResponse<CartDto>.Ok(cart, "Cart retrieved successfully");
    }
}
