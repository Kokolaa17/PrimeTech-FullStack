using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Product.GetAllProducts;

public record ProductDto(
    int Id,
    string Name,
    string Description,
    decimal Price,
    decimal? OldPrice,
    int CategoryId,
    string? CategoryName,
    int BrandId,
    string? BrandName,
    int Stock,
    int WarrantyMonths,
    List<string> Images,
    double AverageRating,
    int ReviewsCount,
    int SalesCount,
    string Status,
    DateTime CreatedAt
);
