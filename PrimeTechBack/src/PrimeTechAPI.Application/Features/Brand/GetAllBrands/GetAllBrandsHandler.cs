
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;

namespace PrimeTechAPI.Application.Features.Brand.GetAllBrands;

public class GetAllBrandsHandler : IRequestHandler<GetAllBrandsQuery, ApiResponse<List<PrimeTechAPI.Domain.Entities.Brand>>>
{
    private readonly IApplicationDbContext _context;
    public GetAllBrandsHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<ApiResponse<List<PrimeTechAPI.Domain.Entities.Brand>>> Handle(GetAllBrandsQuery request, CancellationToken cancellationToken)
    {
        var brands = await _context.Brands.ToListAsync(cancellationToken);
        return ApiResponse<List<PrimeTechAPI.Domain.Entities.Brand>>.Ok(brands, "Brands retrieved successfully.");
    }
}
