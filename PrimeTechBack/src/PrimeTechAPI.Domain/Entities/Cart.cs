namespace PrimeTechAPI.Domain.Entities;

public class Cart
{
    private Cart() { }

    public int Id { get; private set; }
    public int UserId { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // Navigation properties
    public User User { get; private set; }
    public ICollection<CartItem> CartItems { get; private set; } = new List<CartItem>();

    public int TotalItems => CartItems?.Sum(ci => ci.Quantity) ?? 0;
    public decimal TotalAmount => CartItems?.Sum(ci => ci.Product.Price * ci.Quantity) ?? 0;

    public static Cart Create(int userId)
    {
        return new Cart
        {
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };
    }
}