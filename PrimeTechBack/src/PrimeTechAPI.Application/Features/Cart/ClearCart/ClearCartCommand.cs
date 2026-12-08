using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;

namespace PrimeTechAPI.Application.Features.Cart.ClearCart;

public record ClearCartCommand(int UserId) : IRequest<ApiResponse<bool>>;
