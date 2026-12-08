
namespace PrimeTechAPI.Domain.Entities;

public class ProductReview
{
    private ProductReview() { }
    public int Id { get; private set; }

    public int UserId { get; private set; }
    public int ProductId { get; private set; }
    public Product Product { get; private set; }
    public string UserName { get; private set; }
    public string Comment { get; private set; }

    // 1-5
    public int Rating { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public ProductReview(
        int productId,
        int userId,       
        string userName,
        string comment,
        int rating)
    {
        ProductId = productId;
        UserId = userId;  
        UserName = userName;
        Comment = comment;
        Rating = rating;
    }
}
