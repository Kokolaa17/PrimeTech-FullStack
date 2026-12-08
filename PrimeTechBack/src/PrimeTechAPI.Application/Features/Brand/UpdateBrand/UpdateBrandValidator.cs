using FluentValidation;

namespace PrimeTechAPI.Application.Features.Brand.UpdateBrand;

public class UpdateBrandValidator : AbstractValidator<UpdateBrandCommand>
{
    public UpdateBrandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Id is required.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required.")
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("Name cannot consist of only spaces.")
            .MaximumLength(100)
            .WithMessage("Name must not exceed 100 characters.");
    }
}