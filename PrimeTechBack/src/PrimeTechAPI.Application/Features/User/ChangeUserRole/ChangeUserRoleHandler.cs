using FluentValidation;
using MediatR;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;

namespace PrimeTechAPI.Application.Features.User.ChangeUserRole;

public class ChangeUserRoleHandler : IRequestHandler<ChangeUserRoleCommand, ApiResponse<string>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<ChangeUserRoleCommand> _validator;

    public ChangeUserRoleHandler(IApplicationDbContext context, IValidator<ChangeUserRoleCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<ApiResponse<string>> Handle(ChangeUserRoleCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            var errorMessages = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
            return ApiResponse<string>.Fail(errorMessages);
        }

        var user = await _context.Users.FindAsync(request.UserId , cancellationToken);

        if (user == null)
        {
            return ApiResponse<string>.Fail("User not found");
        }

        user.ChangeRole(request.NewRole);

        await _context.SaveChangesAsync(cancellationToken);

        return ApiResponse<string>.Ok("User role updated successfully");
    }
}