
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;

namespace PrimeTechAPI.Application.Features.Auth.LogIn;

public class LoginHandler : IRequestHandler<LoginCommand, ApiResponse<string>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<LoginCommand> _validator;
    private readonly IJwtService _jwtService;

    public LoginHandler(
        IApplicationDbContext context,
        IValidator<LoginCommand> validator,
        IJwtService jwtService)
    {
        _context = context;
        _validator = validator;
        _jwtService = jwtService;
    }

    public async Task<ApiResponse<string>> Handle(LoginCommand request, CancellationToken cancellationToken)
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
            return ApiResponse<string>.Fail("Invalid email or password.");

        if (!user.IsVerified)
            return ApiResponse<string>.Fail("Email is not verified.");

        var isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.Password);
        if (!isPasswordValid)
            return ApiResponse<string>.Fail("Invalid email or password.");

        var token = _jwtService.GenerateToken(user);

        return ApiResponse<string>.Ok(token, "Login successful.");
    }
}
