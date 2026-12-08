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

namespace PrimeTechAPI.Application.Features.Auth.VerifyEmail;

public class VerifyEmailHandler : IRequestHandler<VerifyEmailCommand, ApiResponse<string>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<VerifyEmailCommand> _validator;
    private readonly IJwtService _jwtService;

    public VerifyEmailHandler(
        IApplicationDbContext context,
        IValidator<VerifyEmailCommand> validator,
        IJwtService jwtService)
    {
        _context = context;
        _validator = validator;
        _jwtService = jwtService;
    }

    public async Task<ApiResponse<string>> Handle(VerifyEmailCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            return ApiResponse<string>.Fail($"Validation failed: {errors}");
        }

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);

        if (user is null)
            return ApiResponse<string>.Fail("User not found.");

        if (user.IsVerified)
            return ApiResponse<string>.Fail("Email is already verified.");

        if (user.EmailVerificationCode != request.Code)
            return ApiResponse<string>.Fail("Invalid verification code.");

        user.Verify();
        await _context.SaveChangesAsync(cancellationToken);

        var token = _jwtService.GenerateToken(user);

        return ApiResponse<string>.Ok(token, "Email verified successfully.");
    }
}
