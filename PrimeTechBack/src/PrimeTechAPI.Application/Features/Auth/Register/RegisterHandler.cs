using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using BCrypt.Net;
using PrimeTechAPI.Domain.Entities;


namespace PrimeTechAPI.Application.Features.Auth.RegisterUser;

public class RegisterHandler : IRequestHandler<RegisterCommand, ApiResponse<string>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<RegisterCommand> _validator;
    private readonly IJwtService _jwtService;
    private readonly IEmailService _emailService;

    public RegisterHandler(
        IApplicationDbContext context,
        IValidator<RegisterCommand> validator,
        IJwtService jwtService,
        IEmailService emailService)
    {
        _context = context;
        _validator = validator;
        _jwtService = jwtService;
        _emailService = emailService;
    }

    public async Task<ApiResponse<string>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            return ApiResponse<string>.Fail($"Validation failed: {errors}");
        }

        var emailExists = await _context.Users
            .AnyAsync(u => u.Email == request.Email, cancellationToken);

        if (emailExists)
            return ApiResponse<string>.Fail("Email is already in use.");

        var hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);
        var verificationCode = new Random().Next(100000, 999999).ToString();

        var user = PrimeTechAPI.Domain.Entities.User.Create(
            request.Name,
            request.LastName,
            request.Email,
            hashedPassword);

        user.SetVerificationCode(verificationCode);

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        _emailService.SendEmail(
             user.Email,
             "Verify your email – PrimeTech",
             $@"
            <div style='margin:0;padding:0;background:#f5f5f5;font-family:Arial,sans-serif;'>
              <table width='100%' cellpadding='0' cellspacing='0' style='max-width:560px;margin:0 auto;background:#ffffff;border-radius:12px;overflow:hidden;'>

                <!-- Header -->
                <tr>
                  <td style='background:#E8470A;padding:16px 24px;'>
                    <span style='color:#ffffff;font-size:20px;font-weight:bold;'>PrimeTech</span>
                    <span style='color:rgba(255,255,255,0.7);font-size:13px;margin-left:8px;'>Mobiles &amp; Laptops</span>
                  </td>
                </tr>

                <!-- Body -->
                <tr>
                  <td style='padding:32px 24px 16px;'>
                    <h2 style='margin:0 0 8px;font-size:22px;color:#1a1a1a;'>Welcome to PrimeTech!</h2>
                    <p style='margin:0 0 24px;font-size:15px;color:#555;line-height:1.6;'>
                      Thanks for signing up. Use the verification code below to activate your account and start shopping at incredible prices.
                    </p>
                  </td>
                </tr>

                <!-- Code box -->
                <tr>
                  <td style='padding:0 24px 24px;'>
                    <div style='background:#FFF4F0;border:1px solid #F5C4B3;border-radius:10px;padding:24px;text-align:center;'>
                      <p style='margin:0 0 12px;font-size:12px;font-weight:bold;color:#993C1D;letter-spacing:1px;text-transform:uppercase;'>Your verification code</p>
                      <div style='font-size:40px;font-weight:bold;letter-spacing:12px;color:#E8470A;font-family:monospace;'>{verificationCode}</div>
                      <p style='margin:12px 0 0;font-size:12px;color:#993C1D;'>This code expires in 15 minutes</p>
                    </div>
                  </td>
                </tr>

                <!-- Security note -->
                <tr>
                  <td style='padding:0 24px 24px;'>
                    <div style='background:#f9f9f9;border-radius:8px;padding:14px 16px;'>
                      <p style='margin:0;font-size:13px;color:#777;line-height:1.6;'>
                        🔒 If you didn't create a PrimeTech account, you can safely ignore this email.
                      </p>
                    </div>
                  </td>
                </tr>

                <!-- Footer -->
                <tr>
                  <td style='border-top:1px solid #eee;padding:14px 24px;'>
                    <p style='margin:0;font-size:12px;color:#aaa;'>
                      © PrimeTech &nbsp;·&nbsp; info@primetech.com &nbsp;·&nbsp; Free Shipping Worldwide
                    </p>
                  </td>
                </tr>

              </table>
            </div>");

        return ApiResponse<string>.Ok("", "Registration successful. Please check your email for the verification code.");
    }
}
