using MediatR;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Application.Features.Product.GetProductByCategory;
using PrimeTechAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Product.GetAllProducts;

public record GetAllProductsQuery(
    string? Search = null,
    int? CategoryId = null,
    int? BrandId = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    bool? InStock = null,
    double? MinRating = null,   // ← რეიტინგი
    string? SortBy = null,   // price_asc | price_desc | rating | newest | popular
    int Page = 1,
    int PageSize = 20
) : IRequest<ApiResponse<PagedResult<ProductDto>>>;