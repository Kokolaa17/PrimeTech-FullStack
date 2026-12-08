
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;

namespace PrimeTechAPI.Application.Features.Product.GetProductById;

public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, ApiResponse<GetProductByIdDto>>
{
    private readonly IApplicationDbContext _context;

    public GetProductByIdHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<GetProductByIdDto>> Handle(
        GetProductByIdQuery request,
        CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .Include(p => p.Brand)
            .Include(p => p.Category)
            .Include(p => p.Reviews)
            .FirstOrDefaultAsync(p => p.Id == request.id, cancellationToken);

        if (product == null)
            return ApiResponse<GetProductByIdDto>.Fail("Product not found");

        var dto = new GetProductByIdDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            OldPrice = product.OldPrice,
            CategoryId = product.CategoryId,
            BrandId = product.BrandId,
            Stock = product.Stock,
            WarrantyMonths = product.WarrantyMonths,
            Images = product.Images,
            Status = (int)product.Status,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt,
            SalesCount = product.SalesCount,
            TotalRevenue = product.TotalRevenue,
            AverageRating = product.AverageRating,
            ReviewsCount = product.ReviewsCount,
            Category = new { product.Category.Id, product.Category.Name, product.Category.Image},
            Brand = new { product.Brand.Id, product.Brand.Name },
            Reviews = product.Reviews.Select(r => new ProductReviewDto
            {
                Id = r.Id,
                UserId = r.UserId,
                UserName = r.UserName,
                Comment = r.Comment,
                Rating = r.Rating,
                CreatedAt = r.CreatedAt
            }).ToList()
        };

        return ApiResponse<GetProductByIdDto>.Ok(dto);
    }
}
