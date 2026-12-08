using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;

namespace PrimeTechAPI.Application.Features.Brand.UpdateBrand;

public class UpdateBrandHandler : IRequestHandler<UpdateBrandCommand, ApiResponse<string>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<UpdateBrandCommand> _validator;

    public UpdateBrandHandler(IApplicationDbContext context, IValidator<UpdateBrandCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<ApiResponse<string>> Handle(UpdateBrandCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errorMessage = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
            return ApiResponse<string>.Fail(errorMessage);
        }

        var brand = await _context.Brands
            .FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken);

        if (brand == null)
        {
            return ApiResponse<string>.Fail("Brand not found");
        }

        if (request.Name != null)
        {
            brand.ChangeName(request.Name); 
        }

        await _context.SaveChangesAsync(cancellationToken);

        return ApiResponse<string>.Ok("Brand updated successfully");
    }
}