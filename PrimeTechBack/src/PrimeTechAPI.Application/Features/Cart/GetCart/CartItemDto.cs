using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public record CartItemDto(
    int CartItemId,
    int ProductId,
    string ProductName,
    string ProductImage,
    decimal UnitPrice,
    decimal? OldPrice,
    int Quantity,
    decimal SubTotal
);
