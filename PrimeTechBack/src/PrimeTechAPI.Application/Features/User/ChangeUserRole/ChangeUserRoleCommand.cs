using MediatR;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Domain.Enums;
using System;


public record ChangeUserRoleCommand(int UserId, UserRole NewRole) : IRequest<ApiResponse<string>>;
