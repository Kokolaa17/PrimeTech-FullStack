using MediatR;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Application.Features.User.GetUserById;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.User.GetAllUsers;

public record GetAllUsersQuery : IRequest<ApiResponse<List<UserDto>>>;