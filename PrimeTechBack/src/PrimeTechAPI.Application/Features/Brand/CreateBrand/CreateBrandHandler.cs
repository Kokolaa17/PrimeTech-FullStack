
using FluentValidation;
using MediatR;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Domain.Entities;

namespace PrimeTechAPI.Application.Features.Brand.CreateBrand;

public class CreateBrandHandler : IRequestHandler<CreateBrandCommand, ApiResponse<string>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<CreateBrandCommand> _validator;

    public CreateBrandHandler(IApplicationDbContext context, IValidator<CreateBrandCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<ApiResponse<string>> Handle(CreateBrandCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            return ApiResponse<string>.Fail($"Validation failed: {errors}");
        }

        var brand = Domain.Entities.Brand.Create(request.name);
        _context.Brands.Add(brand);
        await _context.SaveChangesAsync(cancellationToken);

        return ApiResponse<string>.Ok(brand.Id.ToString(), "Brand created successfully.");
    }
}
