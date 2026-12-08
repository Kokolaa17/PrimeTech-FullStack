using MediatR;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Order.GetOrdersByStatus;

public record GetOrderByStatusQuery(OrderStatus Status)
    : IRequest<ApiResponse<List<OrderDto>>>;
