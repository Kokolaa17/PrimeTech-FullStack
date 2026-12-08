using PrimeTechAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.User.GetUserById;

public record OrderDto(
    int Id,
    int UserId,
    OrderStatus Status,
    PaymentMethod PaymentMethod,
    decimal TotalAmount,
    DateTime CreatedAt,
    List<OrderItemDto> Items
);

