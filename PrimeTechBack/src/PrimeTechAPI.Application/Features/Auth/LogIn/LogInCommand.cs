using MediatR;
using PrimeTechAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Auth.LogIn;

public record LoginCommand(
    string Email,
    string Password
) : IRequest<ApiResponse<string>>;
