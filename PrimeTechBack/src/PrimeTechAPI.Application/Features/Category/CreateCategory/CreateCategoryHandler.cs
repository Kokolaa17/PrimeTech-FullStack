
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;

namespace PrimeTechAPI.Application.Features.Category.CreateCategory;

public class CreateCategoryHandler : IRequestHandler<CreateCategoryCommand, ApiResponse<string>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<CreateCategoryCommand> _validator;

    public CreateCategoryHandler(IApplicationDbContext context, IValidator<CreateCategoryCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<ApiResponse<string>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            return ApiResponse<string>.Fail($"Validation failed: {errors}");
        }

        var exists = await _context.Categories
            .AnyAsync(c => c.Name.ToLower() == request.Name.ToLower().Trim(), cancellationToken);

        if (exists)
            return ApiResponse<string>.Fail("Category with this name already exists.");

        var category = PrimeTechAPI.Domain.Entities.Category.Create(
            request.Name,
            request.Image); 

        _context.Categories.Add(category);
        await _context.SaveChangesAsync(cancellationToken);

        return ApiResponse<string>.Ok(category.Id.ToString(), "Category created successfully.");
    }
}
