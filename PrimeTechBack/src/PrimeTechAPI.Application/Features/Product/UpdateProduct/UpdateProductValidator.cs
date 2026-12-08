using FluentValidation;

namespace PrimeTechAPI.Application.Features.Product.UpdateProduct;

public class UpdateProductValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductValidator()
    {

        RuleFor(x => x.Name)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(100)
            .When(x => x.Name is not null);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MinimumLength(10)
            .MaximumLength(1000)
            .When(x => x.Description is not null);

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .When(x => x.Price.HasValue);

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Stock cannot be negative")
            .When(x => x.Stock.HasValue);

        RuleFor(x => x.CategoryId)
            .GreaterThan(0)
            .When(x => x.CategoryId.HasValue);

        RuleFor(x => x.BrandId)
            .GreaterThan(0)
            .When(x => x.BrandId.HasValue);

        RuleFor(x => x.WarrantyMonths)
            .GreaterThanOrEqualTo(0)
            .When(x => x.WarrantyMonths.HasValue);

        RuleFor(x => x.Images)
            .NotEmpty()
            .Must(x => x!.Count >= 3)
            .WithMessage("Product must have at least 3 images")
            .When(x => x.Images is not null);

        RuleForEach(x => x.Images!)
            .NotEmpty()
            .Must(uri => Uri.IsWellFormedUriString(uri, UriKind.Absolute))
            .WithMessage("Invalid image url")
            .When(x => x.Images is not null);
    }
}