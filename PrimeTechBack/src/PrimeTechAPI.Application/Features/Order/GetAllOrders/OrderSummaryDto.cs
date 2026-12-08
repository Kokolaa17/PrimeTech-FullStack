using PrimeTechAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Order.GetAllOrders;

public record OrderSummaryDto(
    int Id,
    int UserId,
    string UserFullName,
    OrderStatus Status,
    PaymentMethod PaymentMethod,
    decimal TotalAmount,
    int ItemCount,
    DateTime CreatedAt
);
