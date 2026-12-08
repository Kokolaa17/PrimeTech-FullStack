using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Features.Products.CreateProduct;
using PrimeTechAPI.Domain.Entities;
using PrimeTechAPI.Application.Common;

public class CreateProductHandler
    : IRequestHandler<CreateProductCommand, ApiResponse<int>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<CreateProductCommand> _validator;

    public CreateProductHandler(
        IApplicationDbContext context,
        IValidator<CreateProductCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<ApiResponse<int>> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            return ApiResponse<int>.Fail(
                string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage))
            );
        }

        var categoryExists = await _context.Categories
            .AnyAsync(x => x.Id == request.categoryId, cancellationToken);

        if (!categoryExists)
            return ApiResponse<int>.Fail("Category not found");

        var brandExists = await _context.Brands
            .AnyAsync(x => x.Id == request.brandId, cancellationToken);

        if (!brandExists)
            return ApiResponse<int>.Fail("Brand not found");

        var productExists = await _context.Products
            .AnyAsync(x => x.Name.ToLower() == request.name.ToLower(), cancellationToken);

        if (productExists)
            return ApiResponse<int>.Fail("Product with this name already exists!");

        var product = Product.Create(
            request.name,
            request.description,
            request.price,
            request.categoryId,
            request.brandId,
            request.stock,
            request.images,
            request.warrantyMonths
        );

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        return ApiResponse<int>.Ok(product.Id, "Product created successfully");
    }
}