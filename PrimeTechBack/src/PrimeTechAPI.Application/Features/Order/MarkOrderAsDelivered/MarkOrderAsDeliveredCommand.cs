using MediatR;
using PrimeTechAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Order.MarkOrderAsDelivered;

public record MarkOrderAsDeliveredCommand(int OrderId, int AdminId)
    : IRequest<ApiResponse<bool>>;

