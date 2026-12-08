namespace PrimeTechAPI.Domain.Entities;

public class OrderItem
{
    private OrderItem() { }

    public int Id { get; private set; }
    public int OrderId { get; private set; }
    public int ProductId { get; private set; }
    public int Quantity { get; private set; }
    public decimal Price { get; private set; }

    // Navigation properties
    public Order Order { get; private set; }
    public Product Product { get; private set; }

    public static OrderItem Create(
        int productId,
        int quantity,
        decimal price)
    {
        return new OrderItem
        {
            ProductId = productId,
            Quantity = quantity,
            Price = price
        };
    }
}