using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore; 
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;

namespace PrimeTechAPI.Application.Features.Category.DeleteCategory;

internal class DeleteCategoryHandler : IRequestHandler<DeleteCategoryCommand, ApiResponse<string>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<DeleteCategoryCommand> _validator; 

    public DeleteCategoryHandler(IApplicationDbContext context, IValidator<DeleteCategoryCommand> validator)
    {
        _context = context;
        _validator = validator; 
    }

    public async Task<ApiResponse<string>> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            return ApiResponse<string>.Fail($"Validation failed: {errors}");
        }

        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (category == null)
        {
            return ApiResponse<string>.Fail("Category not found.");
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync(cancellationToken);

        return ApiResponse<string>.Ok(null, "Category deleted successfully.");
    }
}