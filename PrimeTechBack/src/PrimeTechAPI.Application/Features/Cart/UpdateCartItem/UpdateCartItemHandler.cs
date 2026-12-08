using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;

namespace PrimeTechAPI.Application.Features.Cart.UpdateCartItem;

public class UpdateCartItemHandler : IRequestHandler<UpdateCartItemCommand, ApiResponse<bool>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<UpdateCartItemCommand> _validator;

    public UpdateCartItemHandler(IApplicationDbContext context, IValidator<UpdateCartItemCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<ApiResponse<bool>> Handle(UpdateCartItemCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
            return ApiResponse<bool>.Fail(string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));

        var cart = await _context.Carts
            .Include(c => c.CartItems)
            .FirstOrDefaultAsync(c => c.UserId == request.UserId, cancellationToken);

        if (cart is null)
            return ApiResponse<bool>.Fail("Cart not found");

        var item = cart.CartItems.FirstOrDefault(ci => ci.Id == request.CartItemId);
        if (item is null)
            return ApiResponse<bool>.Fail("Cart item not found");

        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == item.ProductId, cancellationToken);
        if (product is null)
            return ApiResponse<bool>.Fail("Product not found");

        if (product.Stock < request.Quantity)
            return ApiResponse<bool>.Fail($"Only {product.Stock} units available in stock");

        item.UpdateQuantity(request.Quantity);
        await _context.SaveChangesAsync(cancellationToken);

        return ApiResponse<bool>.Ok(true, "Cart item updated successfully");
    }
}