using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Cart.AddToCart;

public class AddToCartHandler : IRequestHandler<AddToCartCommand, ApiResponse<int>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<AddToCartCommand> _validator;
 
    public AddToCartHandler(IApplicationDbContext context, IValidator<AddToCartCommand> validator)
    {
        _context = context;
        _validator = validator;
    }
 
    public async Task<ApiResponse<int>> Handle(AddToCartCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
            return ApiResponse<int>.Fail(string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
 
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken);
        if (product is null)
            return ApiResponse<int>.Fail("Product not found");
 
        if (product.Stock < request.Quantity)
            return ApiResponse<int>.Fail($"Only {product.Stock} units available in stock");
 
        var cart = await _context.Carts
            .Include(c => c.CartItems)
            .FirstOrDefaultAsync(c => c.UserId == request.UserId, cancellationToken);
 
        if (cart is null)
        {
            cart = PrimeTechAPI.Domain.Entities.Cart.Create(request.UserId);
            _context.Carts.Add(cart);
            await _context.SaveChangesAsync(cancellationToken);
        }
 
        var existingItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == request.ProductId);
        if (existingItem is not null)
        {
            var newQty = existingItem.Quantity + request.Quantity;
            if (product.Stock < newQty)
                return ApiResponse<int>.Fail($"Cannot add {request.Quantity} more. Only {product.Stock - existingItem.Quantity} units left");
 
            existingItem.UpdateQuantity(newQty);
        }
        else
        {
            var cartItem = CartItem.Create(cart.Id, request.ProductId, request.Quantity);
            _context.CartItems.Add(cartItem);
        }
 
        await _context.SaveChangesAsync(cancellationToken);
        return ApiResponse<int>.Ok(cart.Id, "Item added to cart successfully");
    }
}
