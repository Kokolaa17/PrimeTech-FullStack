using MediatR;
using PrimeTechAPI.Application.Common;

public record RegisterCommand(
    string Name,
    string LastName,
    string Email,
    string Password
) : IRequest<ApiResponse<string>>;
