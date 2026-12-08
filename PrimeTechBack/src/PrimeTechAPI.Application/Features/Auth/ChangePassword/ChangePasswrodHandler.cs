using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Auth.ChangePassword;

public class ChangePasswrodHandler : IRequestHandler<ChangePasswordCommand, ApiResponse<string>>
{
    private readonly IApplicationDbContext _context;
    private readonly IJwtService _jwtService;
    private readonly IValidator<ChangePasswordCommand> _validator;

    public ChangePasswrodHandler(IApplicationDbContext context, IJwtService jwtService, IValidator<ChangePasswordCommand> validator)
    {
        _context = context;
        _jwtService = jwtService;
        _validator = validator;
    }

    public async Task<ApiResponse<string>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            return ApiResponse<string>.Fail($"Validation failed: {errors}");
        }

        // Validate the short-lived reset token
        var userId = _jwtService.ValidatePasswordResetToken(request.ResetToken);
        if (userId is null)
            return ApiResponse<string>.Fail("Invalid or expired reset token.");

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == userId.Value, cancellationToken); 

        if (user is null)
            return ApiResponse<string>.Fail("User not found.");

        var hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        user.ChangePassword(hashedPassword);
        await _context.SaveChangesAsync(cancellationToken);

        return ApiResponse<string>.Ok(null, "Password changed successfully.");
    }
}
