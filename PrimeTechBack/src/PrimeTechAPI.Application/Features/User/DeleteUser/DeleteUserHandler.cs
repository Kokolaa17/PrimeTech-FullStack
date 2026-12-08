using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Application.Features.User.DeleteUser;

public class DeleteUserHandler : IRequestHandler<DeleteUserCommand, ApiResponse<string>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<DeleteUserCommand> _validator;

    public DeleteUserHandler(
        IApplicationDbContext context,
        IValidator<DeleteUserCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<ApiResponse<string>> Handle(
        DeleteUserCommand request,
        CancellationToken cancellationToken)
    {
        var validationResult =
            await _validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            var errorMessage = string.Join(", ",
                validationResult.Errors.Select(e => e.ErrorMessage));

            return ApiResponse<string>.Fail(errorMessage);
        }

        var user = await _context.Users
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (user == null)
        {
            return ApiResponse<string>.Fail("User not found");
        }

        _context.Users.Remove(user);

        await _context.SaveChangesAsync(cancellationToken);

        return ApiResponse<string>.Ok("User deleted successfully");
    }
}