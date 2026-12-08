using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Auth.VerifyResetCode;

public class VerifyResetCodeHandler : IRequestHandler<VerifyResetCodeCommand, ApiResponse<string>>
{
    private readonly IApplicationDbContext _context;
    private readonly IJwtService _jwtService;

    public VerifyResetCodeHandler(IApplicationDbContext context, IJwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    public async Task<ApiResponse<string>> Handle(VerifyResetCodeCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);

        if (user is null)
            return ApiResponse<string>.Fail("Invalid code.");

        if (user.PasswordResetCode != request.Code)
            return ApiResponse<string>.Fail("Invalid code.");

        if (user.PasswordResetCodeExpiry < DateTime.UtcNow)
            return ApiResponse<string>.Fail("Code has expired.");

        user.ClearPasswordResetCode();
        await _context.SaveChangesAsync(cancellationToken);

        var resetToken = _jwtService.GeneratePasswordResetToken(user); // short-lived, e.g. 10 min
        return ApiResponse<string>.Ok(resetToken, "Code verified.");
    }
}
