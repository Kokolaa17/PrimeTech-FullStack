using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public record CartDto(
    int CartId,
    int UserId,
    List<CartItemDto> Items,
    int TotalItems,
    decimal TotalAmount
);
