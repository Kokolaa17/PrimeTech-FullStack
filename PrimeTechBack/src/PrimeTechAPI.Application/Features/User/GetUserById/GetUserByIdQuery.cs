using MediatR;
using PrimeTechAPI.Application.Common;

namespace PrimeTechAPI.Application.Features.User.GetUserById;

public record GetUserByIdQuery(int Id)
    : IRequest<ApiResponse<UserDto>>;