using MediatR;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Domain.Entities;

namespace PrimeTechAPI.Application.Features.Category.GetAllCategories;

public record GetAllCategoriesQuery
    : IRequest<ApiResponse<List<PrimeTechAPI.Domain.Entities.Category>>>;