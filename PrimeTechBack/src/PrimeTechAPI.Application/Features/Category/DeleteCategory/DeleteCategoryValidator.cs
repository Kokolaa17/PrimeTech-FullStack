using FluentValidation;

namespace PrimeTechAPI.Application.Features.Category.DeleteCategory;

public class DeleteCategoryValidator : AbstractValidator<DeleteCategoryCommand>
{
    public DeleteCategoryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Category ID is required.")
            .GreaterThan(0).WithMessage("Id must be greater than 0.");
    }
}