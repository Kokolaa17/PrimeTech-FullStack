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

namespace PrimeTechAPI.Application.Features.Product.AddProductReview;

public class AddReviewCommandHandler : IRequestHandler<AddReviewCommand, ApiResponse<int>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<AddReviewCommand> _validator;

    public AddReviewCommandHandler(
        IApplicationDbContext context,
        IValidator<AddReviewCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<ApiResponse<int>> Handle(
        AddReviewCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Validation
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
            return ApiResponse<int>.Fail(
                string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));

        // 2. Product + reviews
        var product = await _context.Products
            .Include(p => p.Reviews)
            .FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken);
        if (product is null)
            return ApiResponse<int>.Fail("Product not found.");

        // 3. Verify purchase (must have a DELIVERED order containing this product)
        var hasPurchased = await _context.Orders
            .AnyAsync(o =>
                o.UserId == request.UserId &&
                o.Status == PrimeTechAPI.Domain.Enums.OrderStatus.DELIVERED &&
                o.OrderItems.Any(i => i.ProductId == request.ProductId),
                cancellationToken);
        if (!hasPurchased)
            return ApiResponse<int>.Fail("You can only review products you have purchased and received.");

        // 4. Domain — guards duplicate review + rating range
        try
        {
            product.AddReview(request.UserId, request.UserName, request.Comment, request.Rating);
        }
        catch (InvalidOperationException ex)
        {
            return ApiResponse<int>.Fail(ex.Message);
        }

        // 5. Persist
        await _context.SaveChangesAsync(cancellationToken);

        var reviewId = product.Reviews.Last().Id;
        return ApiResponse<int>.Ok(reviewId, "Review added successfully.");
    }
}