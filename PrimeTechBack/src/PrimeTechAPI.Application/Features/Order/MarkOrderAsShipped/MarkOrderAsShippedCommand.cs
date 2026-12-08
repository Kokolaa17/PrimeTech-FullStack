using MediatR;
using PrimeTechAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Order.MarkOrderAsShipped;

public record MarkOrderAsShippedCommand(int OrderId, int AdminId)
    : IRequest<ApiResponse<bool>>;