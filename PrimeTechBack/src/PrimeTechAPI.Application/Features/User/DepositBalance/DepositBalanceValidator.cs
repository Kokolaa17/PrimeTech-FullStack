using FluentValidation;
using PrimeTechAPI.Application.Features.User.DepositBalance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public class DepositBalanceValidator : AbstractValidator<DepositBalanceCommand>
{
    public DepositBalanceValidator()
    {
        RuleFor(x => x.id)
            .GreaterThan(0)
            .WithMessage("Invalid user id.");

        RuleFor(x => x.amount)
            .GreaterThan(0)
            .WithMessage("Deposit amount must be greater than 0.");
    }
}
