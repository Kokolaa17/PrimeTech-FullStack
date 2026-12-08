using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.RemoveProductReview;

public class RemoveReviewCommandHandler : IRequestHandler<RemoveReviewCommand, ApiResponse<bool>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<RemoveReviewCommand> _validator;

    public RemoveReviewCommandHandler(
        IApplicationDbContext context,
        IValidator<RemoveReviewCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<ApiResponse<bool>> Handle(
        RemoveReviewCommand request,
        CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
            return ApiResponse<bool>.Fail(
                string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));

        var product = await _context.Products
            .Include(p => p.Reviews)
            .FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken);
        if (product is null)
            return ApiResponse<bool>.Fail("Product not found.");

        try
        {
            product.RemoveReview(request.ReviewId, request.UserId);
        }
        catch (InvalidOperationException ex)
        {
            return ApiResponse<bool>.Fail(ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            return ApiResponse<bool>.Fail(ex.Message);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return ApiResponse<bool>.Ok(true, "Review removed successfully.");
    }
}
