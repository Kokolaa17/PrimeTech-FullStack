using PrimeTechAPI.Domain.Enums;

namespace PrimeTechAPI.Domain.Entities;

public class Product
{
    private Product() { }
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public decimal Price { get; private set; }
    public decimal? OldPrice { get; set; } 
    public int CategoryId { get; private set; }
    public int BrandId { get; private set; }
    public int Stock { get; private set; }
    public int WarrantyMonths { get; private set; }
    public List<string> Images { get; private set; } = new();
    public ICollection<ProductReview> Reviews { get; private set; } = new List<ProductReview>();
    public double AverageRating =>
        Reviews.Any() ? Reviews.Average(r => r.Rating) : 0;
    public int ReviewsCount => Reviews.Count;
    public ProductStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public int SalesCount { get; private set; } = 0;
    public decimal TotalRevenue { get; private set; } = 0m;
    // Navigation properties
    public Category Category { get; private set; }
    public Brand Brand { get; private set; }


    // methods
    public static Product Create(
        string name,
        string description,
        decimal price,
        int categoryId,
        int brandId,
        int stock,
        List<string> images,
        int warrantyMonths
        )
    {
        return new Product
        {
            Name = name,
            Description = description,
            Price = price,
            CategoryId = categoryId,
            BrandId = brandId,
            Stock = stock,
            Images = images,
            WarrantyMonths = warrantyMonths,
            Status = ProductStatus.ACTIVE,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public void ChangeName(string name)
    {
        Name = name;
        UpdateTimestamp();
    }

    public void ChangeDescription(string description)
    {
        Description = description;
        UpdateTimestamp();
    }

    public void ChangePrice(decimal price)
    {
        if (price < Price)
        {
            OldPrice = Price;
        }

        if (price >= Price)
        {
            OldPrice = null;
        }

        Price = price;
        UpdateTimestamp();
    }

    public void ChangeImages(List<string> images)
    {
        Images = images;
        UpdateTimestamp();
    }

    public void ChangeStock(int stock)
    {
        Stock = stock;
        UpdateTimestamp();
    }

    public void ChangeCategory(int categoryId)
    {
        CategoryId = categoryId;
        UpdateTimestamp();
    }

    public void ChangeBrand(int brandId)
    {
        BrandId = brandId;
        UpdateTimestamp();
    }

    public void ChangeWarranty(int warrantyMonths)
    {
        WarrantyMonths = warrantyMonths;
        UpdateTimestamp();
    }

    private void UpdateTimestamp()
    {
        UpdatedAt = DateTime.UtcNow;
    }

    public void RegisterSale(int quantity, decimal price)
    {
        SalesCount += quantity;      
        TotalRevenue += price * quantity;
    }

    public void ReverseSale(int quantity, decimal price)
    {
        SalesCount -= quantity;
        TotalRevenue -= price * quantity;
    }

    public void AddReview(int userId, string userName, string comment, int rating)
    {
        if (rating < 1 || rating > 5)
            throw new InvalidOperationException("Rating must be between 1 and 5.");

        bool alreadyReviewed = Reviews.Any(r => r.UserName == userName);
        if (alreadyReviewed)
            throw new InvalidOperationException("User has already reviewed this product.");

        var review = new ProductReview(Id, userId, userName, comment, rating); // ✅ userId დაამატე
        Reviews.Add(review);
        UpdateTimestamp();
    }

    public void RemoveReview(int reviewId, int userId)
    {
        var review = Reviews.FirstOrDefault(r => r.Id == reviewId);

        if (review == null)
            throw new InvalidOperationException("Review not found.");

        if (review.UserId != userId)
            throw new UnauthorizedAccessException("You can only remove your own review.");

        Reviews.Remove(review);
        UpdateTimestamp();
    }
}