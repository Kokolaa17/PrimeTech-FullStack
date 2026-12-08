using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Domain.Entities;

namespace PrimeTechAPI.Application.Features.Category.GetAllCategories;

public class GetAllCategoriesHandler
    : IRequestHandler<GetAllCategoriesQuery, ApiResponse<List<PrimeTechAPI.Domain.Entities.Category>>>
{
    private readonly IApplicationDbContext _context;

    public GetAllCategoriesHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<List<PrimeTechAPI.Domain.Entities.Category>>> Handle(
        GetAllCategoriesQuery request,
        CancellationToken cancellationToken)
    {
        var categories = await _context.Categories
            .ToListAsync(cancellationToken);

        return ApiResponse<List<PrimeTechAPI.Domain.Entities.Category>>.Ok(categories);
    }
}