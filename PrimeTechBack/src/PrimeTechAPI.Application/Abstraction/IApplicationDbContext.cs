
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Domain.Entities;

namespace PrimeTechAPI.Application.Abstraction;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Product> Products { get; }
    DbSet<Category> Categories { get; }
    DbSet<ShippingAddress> ShippingAddresses { get; }
    DbSet<Order> Orders { get; }
    DbSet<OrderItem> OrderItems { get; }
    DbSet<Cart> Carts { get; }
    DbSet<CartItem> CartItems { get; }
    DbSet<ProductReview> productReviews { get; set; }
    DbSet<Brand> Brands { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
