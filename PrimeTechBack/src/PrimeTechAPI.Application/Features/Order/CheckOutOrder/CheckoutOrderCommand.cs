using MediatR;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Order.CheckOutOrder;

public record CheckoutOrderCommand(
    int UserId,
    int ShippingAddressId,
    PaymentMethod PaymentMethod
) : IRequest<ApiResponse<int>>;