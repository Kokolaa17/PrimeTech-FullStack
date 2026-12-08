using MediatR;
using PrimeTechAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Order.CancelOrder;

public record CancelOrderCommand(int OrderId, int RequesterId, bool IsAdmin)
    : IRequest<ApiResponse<bool>>;
