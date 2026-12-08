using MediatR;
using PrimeTechAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Auth.ChangePassword;

public record ChangePasswordCommand(
    string ResetToken,
    string NewPassword,
    string ConfirmPassword
) : IRequest<ApiResponse<string>>;
