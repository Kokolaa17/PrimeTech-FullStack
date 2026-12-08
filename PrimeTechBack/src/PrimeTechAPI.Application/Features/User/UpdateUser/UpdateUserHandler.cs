using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Application.Features.User.UpdateUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class UpdateUserHandler
    : IRequestHandler<UpdateUserCommand, ApiResponse<string>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<UpdateUserCommand> _validator;

    public UpdateUserHandler(
        IApplicationDbContext context,
        IValidator<UpdateUserCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<ApiResponse<string>> Handle(
        UpdateUserCommand request,
        CancellationToken cancellationToken)
    {
        var validationResult =
            await _validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            var errors = string.Join(", ",
                validationResult.Errors.Select(x => x.ErrorMessage));

            return ApiResponse<string>.Fail(errors);
        }

        var user = await _context.Users
    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (user == null)
        {
            return ApiResponse<string>.Fail("User not found");
        }

        user.Update(
            request.FirstName,
            request.LastName,
            request.Email,
            request.AvatarUrl,
            request.Role
        );

        await _context.SaveChangesAsync(cancellationToken);

        return ApiResponse<string>.Ok("User updated successfully");
    }
}
