using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;

namespace PrimeTechAPI.Application.Features.Product.DeleteProduct;

public class DeleteProductHandler : IRequestHandler<DeleteProductCommand, ApiResponse<string>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<DeleteProductCommand> _validator;

    public DeleteProductHandler(
        IApplicationDbContext context,
        IValidator<DeleteProductCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<ApiResponse<string>> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errorMessage = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
            return ApiResponse<string>.Fail(errorMessage);
        }

        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);
        if (product == null)
        {
            return ApiResponse<string>.Fail("Product not found");
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync(cancellationToken);

        return ApiResponse<string>.Ok("Product deleted");
    }
}