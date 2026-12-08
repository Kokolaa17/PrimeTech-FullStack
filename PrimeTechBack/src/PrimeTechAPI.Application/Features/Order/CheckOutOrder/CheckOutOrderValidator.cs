using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Order.CheckOutOrder;

public class CheckoutOrderValidator : AbstractValidator<CheckoutOrderCommand>
{
    public CheckoutOrderValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0).WithMessage("UserId must be valid");
    }
}
