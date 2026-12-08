using FluentValidation;

namespace PrimeTechAPI.Application.Features.Cart.UpdateCartItem;

public class UpdateCartItemCommandValidator : AbstractValidator<UpdateCartItemCommand>
{
    public UpdateCartItemCommandValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0).WithMessage("UserId must be valid");

        RuleFor(x => x.CartItemId)
            .GreaterThan(0).WithMessage("CartItemId must be valid");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be at least 1")
            .LessThanOrEqualTo(100).WithMessage("Cannot set more than 100 units");
    }
}