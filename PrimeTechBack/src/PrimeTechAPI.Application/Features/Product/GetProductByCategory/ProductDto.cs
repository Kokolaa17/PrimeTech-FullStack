using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Product.GetProductByCategory;

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? OldPrice { get; set; }
    public int Stock { get; set; }
    public int WarrantyMonths { get; set; }
    public List<string> Images { get; set; } = new();
    public double AverageRating { get; set; }
    public int ReviewsCount { get; set; }
    public int SalesCount { get; set; }
    public DateTime CreatedAt { get; set; }

    public CategoryDto Category { get; set; } = null!;
    public BrandDto Brand { get; set; } = null!;
    public List<ProductReviewDto> Reviews { get; set; } = new();
}

public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Image { get; set; }
}

public class BrandDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

