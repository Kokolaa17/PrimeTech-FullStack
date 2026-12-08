using MediatR;
using PrimeTechAPI.Application.Common;

public record RemoveFromCartCommand(int UserId, int CartItemId) : IRequest<ApiResponse<bool>>;
