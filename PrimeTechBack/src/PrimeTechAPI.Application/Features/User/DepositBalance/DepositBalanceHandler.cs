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

namespace PrimeTechAPI.Application.Features.User.DepositBalance;

public class DepositBalanceHandler
    : IRequestHandler<DepositBalanceCommand, ApiResponse<string>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<DepositBalanceCommand> _validator;

    public DepositBalanceHandler(IApplicationDbContext context, IValidator<DepositBalanceCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<ApiResponse<string>> Handle(DepositBalanceCommand command, CancellationToken cancellationToken)
    {
        var validationResult = this._validator.Validate(command);
        if (!validationResult.IsValid)
        {
            var errorMessages = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
            return ApiResponse<string>.Fail(errorMessages);
        }

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == command.id, cancellationToken);

        if (user == null)
        {
            return ApiResponse<string>.Fail("User not found");
        }

        user.updateBalance(command.amount);

        await _context.SaveChangesAsync(cancellationToken);

        return ApiResponse<string>.Ok(
            $"Successfully deposited {command.amount} $");
    }
}
