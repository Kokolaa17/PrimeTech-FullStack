using MediatR;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.User.UpdateUser;

public record UpdateUserCommand(
    int Id,
    string? FirstName,
    string? LastName,
    string? Email,
    string? AvatarUrl,
    UserRole? Role
) : IRequest<ApiResponse<string>>;
