using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Product.GetProductById;

public class GetProductByIdDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public decimal? OldPrice { get; set; }
    public int CategoryId { get; set; }
    public int BrandId { get; set; }
    public int Stock { get; set; }
    public int WarrantyMonths { get; set; }
    public List<string> Images { get; set; }
    public int Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int SalesCount { get; set; }
    public decimal TotalRevenue { get; set; }
    public double AverageRating { get; set; }
    public int ReviewsCount { get; set; }
    public object Category { get; set; }
    public object Brand { get; set; }
    public List<ProductReviewDto> Reviews { get; set; }
}
