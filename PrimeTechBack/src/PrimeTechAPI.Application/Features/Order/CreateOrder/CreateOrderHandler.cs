using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Application.Features.Order.CreateOrder;
using PrimeTechAPI.Domain.Entities;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, ApiResponse<string>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<CreateOrderCommand> _validator;

    public CreateOrderHandler(IApplicationDbContext context, IValidator<CreateOrderCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<ApiResponse<string>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            return ApiResponse<string>.Fail($"Validation failed: {errors}");
        }

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user is null)
            return ApiResponse<string>.Fail("User not found.");

        if (!user.IsVerified)
            return ApiResponse<string>.Fail("User account is not verified.");

        var addressExists = await _context.ShippingAddresses
            .AnyAsync(a => a.Id == request.ShippingAddressId && a.UserId == request.UserId, cancellationToken);

        if (!addressExists)
            return ApiResponse<string>.Fail("Shipping address not found.");

        var orderItems = new List<OrderItem>();
        foreach (var item in request.Items)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(x => x.Id == item.ProductId, cancellationToken);

            if (product is null)
                return ApiResponse<string>.Fail($"Product {item.ProductId} not found.");

            if (product.Stock < item.Quantity)
                return ApiResponse<string>.Fail($"Not enough stock for '{product.Name}'. Available: {product.Stock}");

            orderItems.Add(OrderItem.Create(product.Id, item.Quantity, product.Price));
        }

        var order = Order.Create(
            request.UserId,
            request.ShippingAddressId,
            request.PaymentMethod,
            orderItems
        );

        foreach (var item in request.Items)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(x => x.Id == item.ProductId, cancellationToken);

            product!.ChangeStock(product.Stock - item.Quantity);
        }

        var cart = await _context.Carts
            .Include(c => c.CartItems)
            .FirstOrDefaultAsync(c => c.UserId == request.UserId, cancellationToken);

        if (cart is not null && cart.CartItems.Any())
            _context.CartItems.RemoveRange(cart.CartItems);

        user.CompletePurchase(order.TotalAmount);

        _context.Orders.Add(order);
        await _context.SaveChangesAsync(cancellationToken);

        return ApiResponse<string>.Ok(order.Id.ToString(), "Order created successfully.");
    }
}
