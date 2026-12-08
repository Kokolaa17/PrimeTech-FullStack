using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.ShippingAddress.AddShippingAddress;

public class AddShippingAddressCommandValidator : AbstractValidator<AddShippingAddressCommand>
{
    public AddShippingAddressCommandValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("UserId must be valid");
        RuleFor(x => x.Street).NotEmpty().WithMessage("Street is required").MaximumLength(200);
        RuleFor(x => x.City).NotEmpty().WithMessage("City is required").MaximumLength(100);
        RuleFor(x => x.Country).NotEmpty().WithMessage("Country is required").MaximumLength(100);
        RuleFor(x => x.ZipCode).NotEmpty().WithMessage("ZipCode is required").MaximumLength(20);
    }
}
