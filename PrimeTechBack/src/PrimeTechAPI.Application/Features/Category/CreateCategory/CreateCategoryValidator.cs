
using FluentValidation;

namespace PrimeTechAPI.Application.Features.Category.CreateCategory;

public class CreateCategoryValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Category name is required.")
            .MaximumLength(100).WithMessage("Category name must not exceed 100 characters.");

        RuleFor(x => x.Image)
            .MaximumLength(255).WithMessage("Image URL must not exceed 255 characters.")
            .When(x => !string.IsNullOrEmpty(x.Image));
    }
}

