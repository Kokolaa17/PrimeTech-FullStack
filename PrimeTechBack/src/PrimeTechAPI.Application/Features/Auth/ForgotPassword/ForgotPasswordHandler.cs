using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Auth.ForgotPassword;

public class ForgotPasswordHandler : IRequestHandler<ForgotPasswordCommand, ApiResponse<string>>
{
    private readonly IApplicationDbContext _context;
    private readonly IEmailService _emailService;

    public ForgotPasswordHandler(IApplicationDbContext context, IEmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    public async Task<ApiResponse<string>> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);

        // Always return success to avoid email enumeration
        if (user is null)
            return ApiResponse<string>.Ok(null, "If this email exists, a reset code has been sent.");

        var code = new Random().Next(100000, 999999).ToString();
        user.SetPasswordResetCode(code); // sets code + expiry (e.g. +15 min)
        await _context.SaveChangesAsync(cancellationToken);

        _emailService.SendEmail(
    user.Email,
    "Reset Your Password – PrimeTech",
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
            <h2 style='margin:0 0 8px;font-size:22px;color:#1a1a1a;'>Password Reset Request</h2>
            <p style='margin:0 0 24px;font-size:15px;color:#555;line-height:1.6;'>
              We received a request to reset your PrimeTech account password.
              Use the 6-digit code below to continue the password reset process.
            </p>
          </td>
        </tr>

        <!-- Code box -->
        <tr>
          <td style='padding:0 24px 24px;'>
            <div style='background:#FFF4F0;border:1px solid #F5C4B3;border-radius:10px;padding:24px;text-align:center;'>
              <p style='margin:0 0 12px;font-size:12px;font-weight:bold;color:#993C1D;letter-spacing:1px;text-transform:uppercase;'>
                Your reset code
              </p>
              <div style='font-size:40px;font-weight:bold;letter-spacing:12px;color:#E8470A;font-family:monospace;'>
                {code}
              </div>
              <p style='margin:12px 0 0;font-size:12px;color:#993C1D;'>
                This 6-digit code expires in 15 minutes
              </p>
            </div>
          </td>
        </tr>

        <!-- Security note -->
        <tr>
          <td style='padding:0 24px 24px;'>
            <div style='background:#f9f9f9;border-radius:8px;padding:14px 16px;'>
              <p style='margin:0;font-size:13px;color:#777;line-height:1.6;'>
                🔒 If you did not request a password reset, you can safely ignore this email. Your password will remain unchanged.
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

        return ApiResponse<string>.Ok(null, "If this email exists, a reset code has been sent.");
    }
}
