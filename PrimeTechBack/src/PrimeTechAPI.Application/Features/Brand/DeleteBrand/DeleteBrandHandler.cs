using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Brand.DeleteBrand;

public class DeleteBrandHandler : IRequestHandler<DeleteBrandCommand, ApiResponse<string>>
{
    private readonly IApplicationDbContext _context;

    public DeleteBrandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<string>> Handle(DeleteBrandCommand request, CancellationToken cancellationToken)
    {
        // 1. Fetch the brand
        var brand = await _context.Brands
            .FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken);

        if (brand == null)
        {
            return ApiResponse<string>.Fail("Brand not found");
        }

        // 2. Remove it from the context
        _context.Brands.Remove(brand);

        // 3. Persist changes
        await _context.SaveChangesAsync(cancellationToken);

        return ApiResponse<string>.Ok("Brand deleted successfully");
    }
}