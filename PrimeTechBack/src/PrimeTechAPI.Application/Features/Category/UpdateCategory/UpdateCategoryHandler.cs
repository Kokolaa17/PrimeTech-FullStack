using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Application.Features.Category.UpdateCategory;
using PrimeTechAPI.Domain.Entities;

namespace PrimeTechAPI.Application.Features.Category.UpdateCategoryHandler;

public class UpdateCategoryHandler
    : IRequestHandler<UpdateCategoryCommand, ApiResponse<string>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<UpdateCategoryCommand> _validator;

    public UpdateCategoryHandler(
        IApplicationDbContext context,
        IValidator<UpdateCategoryCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<ApiResponse<string>> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
            return ApiResponse<string>.Fail(string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));

        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (category is null)
            return ApiResponse<string>.Fail("Category not found");

        if (request.Name is not null)
            category.ChangeName(request.Name);

        if (request.Image is not null)
            category.ChangeImage(request.Image);

        await _context.SaveChangesAsync(cancellationToken);
        return ApiResponse<string>.Ok("Category updated");
    }
}