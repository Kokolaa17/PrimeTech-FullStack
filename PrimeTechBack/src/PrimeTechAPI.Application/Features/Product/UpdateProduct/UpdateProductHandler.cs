using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;

namespace PrimeTechAPI.Application.Features.Product.UpdateProduct;

public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, ApiResponse<string>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<UpdateProductCommand> _validator;

    public UpdateProductHandler(
        IApplicationDbContext context,
        IValidator<UpdateProductCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<ApiResponse<string>> Handle(
        UpdateProductCommand request,
        CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errorMessage = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
            return ApiResponse<string>.Fail(errorMessage);
        }

        var product = await _context.Products
            .FirstOrDefaultAsync(
                p => p.Id == request.Id,
                cancellationToken);

        if (product == null)
        {
            return ApiResponse<string>.Fail("Product not found");
        }

        // ტრადიციული ველების განახლება
        if (request.Name is not null)
        {
            product.ChangeName(request.Name);
        }

        if (request.Description is not null)
        {
            product.ChangeDescription(request.Description);
        }

        if (request.Price.HasValue)
        {
            product.ChangePrice(request.Price.Value);
        }

        if (request.Images is not null)
        {
            product.ChangeImages(request.Images);
        }

        if (request.Stock.HasValue)
        {
            product.ChangeStock(request.Stock.Value);
        }

        if (request.CategoryId.HasValue)
        {
            product.ChangeCategory(request.CategoryId.Value);
        }

        if (request.BrandId.HasValue)
        {
            product.ChangeBrand(request.BrandId.Value);
        }

        if (request.WarrantyMonths.HasValue)
        {
            product.ChangeWarranty(request.WarrantyMonths.Value);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return ApiResponse<string>.Ok("Product updated successfully");
    }
}