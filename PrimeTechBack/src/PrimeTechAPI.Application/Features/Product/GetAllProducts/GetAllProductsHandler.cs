using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;


namespace PrimeTechAPI.Application.Features.Product.GetAllProducts;

public class GetAllProductsHandler
    : IRequestHandler<GetAllProductsQuery, ApiResponse<PagedResult<ProductDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetAllProductsHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<PagedResult<ProductDto>>> Handle(
        GetAllProductsQuery request,
        CancellationToken cancellationToken)
    {
        var query = _context.Products
            .Include(p => p.Reviews)
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .AsQueryable();

        // ── ფილტრები ─────────────────────────────────────────
        if (!string.IsNullOrWhiteSpace(request.Search))
            query = query.Where(p =>
                p.Name.ToLower().Contains(request.Search.ToLower()) ||
                p.Description.ToLower().Contains(request.Search.ToLower()));

        if (request.CategoryId.HasValue)
            query = query.Where(p => p.CategoryId == request.CategoryId);

        if (request.BrandId.HasValue)
            query = query.Where(p => p.BrandId == request.BrandId);

        if (request.MinPrice.HasValue)
            query = query.Where(p => p.Price >= request.MinPrice);

        if (request.MaxPrice.HasValue)
            query = query.Where(p => p.Price <= request.MaxPrice);

        if (request.InStock.HasValue)
            query = request.InStock.Value
                ? query.Where(p => p.Stock > 0)
                : query.Where(p => p.Stock == 0);

        // ── Rating ფილტრი — EF-ში გამოვთვლით ─────────────────
        var products = await query.ToListAsync(cancellationToken);

        if (request.MinRating.HasValue)
            products = products
                .Where(p => p.AverageRating >= request.MinRating.Value)
                .ToList();

        // ── დალაგება ──────────────────────────────────────────
        products = request.SortBy switch
        {
            "price_asc" => products.OrderBy(p => p.Price).ToList(),
            "price_desc" => products.OrderByDescending(p => p.Price).ToList(),
            "rating" => products.OrderByDescending(p => p.AverageRating).ToList(),
            "popular" => products.OrderByDescending(p => p.SalesCount).ToList(),
            "newest" => products.OrderByDescending(p => p.CreatedAt).ToList(),
            _ => products.OrderByDescending(p => p.CreatedAt).ToList(),
        };

        // ── Pagination ────────────────────────────────────────
        var totalCount = products.Count;
        var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

        var paged = products
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(p => new ProductDto(
                p.Id, p.Name, p.Description, p.Price, p.OldPrice,
                p.CategoryId, p.Category?.Name,
                p.BrandId, p.Brand?.Name,
                p.Stock, p.WarrantyMonths, p.Images,
                p.AverageRating, p.ReviewsCount,
                p.SalesCount, p.Status.ToString(), p.CreatedAt))
            .ToList();

        var result = new PagedResult<ProductDto>(paged, totalCount, request.Page, request.PageSize, totalPages);
        return ApiResponse<PagedResult<ProductDto>>.Ok(result);
    }
}
