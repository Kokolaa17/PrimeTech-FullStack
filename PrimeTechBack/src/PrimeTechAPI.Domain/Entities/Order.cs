using PrimeTechAPI.Domain.Enums;

namespace PrimeTechAPI.Domain.Entities;

public class Order
{
    private Order() { }

    public int Id { get; private set; }
    public int UserId { get; private set; }
    public OrderStatus Status { get; private set; }
    public decimal TotalAmount { get; private set; }
    public int ShippingAddressId { get; private set; }
    public PaymentMethod PaymentMethod { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // Navigation properties
    public User User { get; private set; }
    public ShippingAddress ShippingAddress { get; private set; }
    public ICollection<OrderItem> OrderItems { get; private set; } = new List<OrderItem>();

    public static Order Create(
        int userId,
        int shippingAddressId,
        PaymentMethod paymentMethod,
        List<OrderItem> orderItems)
    {
        var status = paymentMethod == PaymentMethod.CARD
        ? OrderStatus.PAID      
        : OrderStatus.PENDING;  

        return new Order
        {
            UserId = userId,
            ShippingAddressId = shippingAddressId,
            PaymentMethod = paymentMethod,
            Status = status,
            CreatedAt = DateTime.UtcNow,
            OrderItems = orderItems,
            TotalAmount = orderItems.Sum(x => x.Price * x.Quantity)
        };
    }

    public void ChangeStatus(OrderStatus newStatus)
    {
        Status = newStatus;
    }

    public void MarkAsPaid()
    {
        if (Status != OrderStatus.PENDING && Status != OrderStatus.DELIVERED)
            throw new InvalidOperationException("Order must be Pending or Delivered to be marked as paid.");

        Status = OrderStatus.PAID;
    }

    public void MarkAsShipped()
    {
        if (Status != OrderStatus.PAID && Status != OrderStatus.PENDING)
            throw new InvalidOperationException("Order must be Paid or Pending to be shipped.");

        Status = OrderStatus.SHIPPED;
    }

    public void MarkAsDelivered()
    {
        if (Status != OrderStatus.SHIPPED)
            throw new InvalidOperationException("Order must be SHIPPED.");
        Status = OrderStatus.DELIVERED;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkAsFinished()
    {
        if (Status != OrderStatus.DELIVERED && Status != OrderStatus.PAID)
            throw new InvalidOperationException("Order must be Delivered or Paid to be finished.");

        Status = OrderStatus.FINISHED;
    }

    public void Cancel()
    {
        Status = OrderStatus.CANCELED;
        CreatedAt = DateTime.UtcNow;
    }
}