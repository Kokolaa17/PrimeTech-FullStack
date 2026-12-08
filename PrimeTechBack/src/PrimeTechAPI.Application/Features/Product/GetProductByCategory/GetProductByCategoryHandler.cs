using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;


namespace PrimeTechAPI.Application.Features.Product.GetProductByCategory;

public class GetProductByCategoryHandler : IRequestHandler<GetProductByCategoryQuery, ApiResponse<List<ProductDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetProductByCategoryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<List<ProductDto>>> Handle(
        GetProductByCategoryQuery query,
        CancellationToken cancellationToken)
    {
        var categoryExists = await _context.Categories
            .AnyAsync(c => c.Id == query.CategoryId, cancellationToken);

        if (!categoryExists)
            return ApiResponse<List<ProductDto>>.Fail("Category not found.");

        var products = await _context.Products
            .Where(p => p.CategoryId == query.CategoryId)
            .Include(p => p.Reviews)
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .ToListAsync(cancellationToken);

        if (!products.Any())
            return ApiResponse<List<ProductDto>>.Fail("No products found for the given category.");

        var dtos = products.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            OldPrice = p.OldPrice,
            Stock = p.Stock,
            WarrantyMonths = p.WarrantyMonths,
            Images = p.Images,
            AverageRating = p.AverageRating,
            ReviewsCount = p.ReviewsCount,
            SalesCount = p.SalesCount,
            CreatedAt = p.CreatedAt,
            Category = new CategoryDto
            {
                Id = p.Category.Id,
                Name = p.Category.Name,
                Image = p.Category.Image
            },
            Brand = new BrandDto
            {
                Id = p.Brand.Id,
                Name = p.Brand.Name
            },
            Reviews = p.Reviews.Select(r => new ProductReviewDto
            {
                Id = r.Id,
                UserId = r.UserId,
                UserName = r.UserName,
                Comment = r.Comment,
                Rating = r.Rating,
                CreatedAt = r.CreatedAt
            }).ToList()
        }).ToList();

        return ApiResponse<List<ProductDto>>.Ok(dtos);
    }
}