using PrimeTechAPI.Domain.Enums;

namespace PrimeTechAPI.Application.Features.User.GetUserById;

public record UserDto(
    int Id,
    string Name,
    string LastName,
    string Email,
    string? AvatarUrl,
    decimal Balance,
    decimal TotalSpent,
    int PurchaseCount,
    int PurchasesBeforeDiscount,
    bool IsVerified,
    UserRole Role,
    List<OrderDto> Orders
);