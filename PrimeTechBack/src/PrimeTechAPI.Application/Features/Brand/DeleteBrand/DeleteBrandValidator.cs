using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Brand.DeleteBrand;

public class DeleteBrandValidator : AbstractValidator<DeleteBrandCommand>
{
    public DeleteBrandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("A valid Brand ID is required.");
    }
}
