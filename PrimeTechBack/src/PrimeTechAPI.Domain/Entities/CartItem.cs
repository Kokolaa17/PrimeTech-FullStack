namespace PrimeTechAPI.Domain.Entities;

public class CartItem
{
    private CartItem() { }

    public int Id { get; private set; }
    public int CartId { get; private set; }
    public int ProductId { get; private set; }
    public int Quantity { get; private set; }

    // Navigation properties
    public Cart Cart { get; private set; }
    public Product Product { get; private set; }

    public static CartItem Create(int cartId, int productId, int quantity)
    {
        return new CartItem
        {
            CartId = cartId,
            ProductId = productId,
            Quantity = quantity
        };
    }

    public void UpdateQuantity(int quantity)
    {
        if (quantity <= 0) throw new ArgumentException("Quantity must be greater than zero");
        Quantity = quantity;
    }
}