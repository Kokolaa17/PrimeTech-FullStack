using FluentValidation;

namespace PrimeTechAPI.Application.Features.Products.CreateProduct;

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(100);

        RuleFor(x => x.description)
            .NotEmpty().WithMessage("Description is required")
            .MaximumLength(500);

        RuleFor(x => x.price)
            .GreaterThan(0).WithMessage("Price must be greater than 0");

        RuleFor(x => x.categoryId)
            .GreaterThan(0).WithMessage("CategoryId must be valid");

        RuleFor(x => x.brandId)
            .GreaterThan(0).WithMessage("BrandId must be valid");

        RuleFor(x => x.stock)
            .GreaterThanOrEqualTo(0).WithMessage("Stock cannot be negative");

        RuleFor(x => x.images)
        .NotEmpty()
        .Must(x => x.Count >= 3)
        .WithMessage("Minimum 3 images are required");

        RuleFor(x => x.warrantyMonths)
            .GreaterThanOrEqualTo(0).WithMessage("Warranty months cannot be negative");
    }
}