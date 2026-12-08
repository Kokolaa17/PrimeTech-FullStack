using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Domain.Entities;
using PrimeTechAPI.Domain.Enums;

namespace PrimeTechAPI.Application.Features.Order.CheckOutOrder;

public class CheckoutOrderHandler : IRequestHandler<CheckoutOrderCommand, ApiResponse<int>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<CheckoutOrderCommand> _validator;

    public CheckoutOrderHandler(IApplicationDbContext context, IValidator<CheckoutOrderCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<ApiResponse<int>> Handle(
        CheckoutOrderCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Validation
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
            return ApiResponse<int>.Fail(
                string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));

        // 2. User
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);
        if (user is null)
            return ApiResponse<int>.Fail("User not found.");
        if (!user.IsVerified)
            return ApiResponse<int>.Fail("User account is not verified.");

        // 3. Cart
        var cart = await _context.Carts
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
            .FirstOrDefaultAsync(c => c.UserId == request.UserId, cancellationToken);
        if (cart is null || !cart.CartItems.Any())
            return ApiResponse<int>.Fail("Cart is empty.");

        // 4. Shipping address
        var shippingAddress = await _context.ShippingAddresses
            .FirstOrDefaultAsync(
                a => a.Id == request.ShippingAddressId && a.UserId == request.UserId,
                cancellationToken);
        if (shippingAddress is null)
            return ApiResponse<int>.Fail("Shipping address not found.");

        // 5. Stock check + build order items
        var orderItems = new List<OrderItem>();
        foreach (var cartItem in cart.CartItems)
        {
            if (cartItem.Product.Stock < cartItem.Quantity)
                return ApiResponse<int>.Fail(
                    $"Insufficient stock for '{cartItem.Product.Name}'.");

            orderItems.Add(OrderItem.Create(
                cartItem.ProductId,
                cartItem.Quantity,
                cartItem.Product.Price));
        }

        // 6. CARD — balance check before creating order
        var totalAmount = orderItems.Sum(i => i.Price * i.Quantity);
        if (request.PaymentMethod == PaymentMethod.CARD)
        {
            if (user.Balance < totalAmount)
                return ApiResponse<int>.Fail("Insufficient balance.");

            user.CompletePurchase(totalAmount); // balance deducted, purchase counted
        }

        // 7. Create order  (CARD → PAID, CASH → PENDING)
        var order = Domain.Entities.Order.Create(
            request.UserId,
            shippingAddress.Id,
            request.PaymentMethod,
            orderItems);

        // 8. Stock deduction — always immediate
        //    RegisterSale  — only when payment is confirmed (CARD now, CASH on MarkAsPaid)
        foreach (var cartItem in cart.CartItems)
        {
            cartItem.Product.ChangeStock(cartItem.Product.Stock - cartItem.Quantity);

            if (request.PaymentMethod == PaymentMethod.CARD)
                cartItem.Product.RegisterSale(cartItem.Quantity, cartItem.Product.Price);
        }

        // 9. CASH — only track purchase count/total-spent, no balance deducted
        if (request.PaymentMethod == PaymentMethod.CASH)
            user.CompletePurchaseWithCash(totalAmount);

        // 10. Persist
        _context.Orders.Add(order);
        _context.CartItems.RemoveRange(cart.CartItems);
        await _context.SaveChangesAsync(cancellationToken);

        return ApiResponse<int>.Ok(order.Id, "Order placed successfully.");
    }
}