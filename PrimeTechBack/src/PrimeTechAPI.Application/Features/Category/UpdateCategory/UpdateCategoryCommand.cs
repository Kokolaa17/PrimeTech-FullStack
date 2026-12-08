using MediatR;
using PrimeTechAPI.Application.Common;

namespace PrimeTechAPI.Application.Features.Category.UpdateCategory;

public record UpdateCategoryCommand(
    int Id,
    string? Name,
    string? Image
) : IRequest<ApiResponse<string>>;