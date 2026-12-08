using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Order.GetAllOrders;

public record PaginatedOrdersDto(
    List<OrderSummaryDto> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages
);