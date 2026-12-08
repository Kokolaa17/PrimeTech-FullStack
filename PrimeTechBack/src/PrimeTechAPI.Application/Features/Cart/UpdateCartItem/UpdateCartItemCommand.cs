using MediatR;
using PrimeTechAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Cart.UpdateCartItem;

public record UpdateCartItemCommand(int UserId, int CartItemId, int Quantity) : IRequest<ApiResponse<bool>>;
