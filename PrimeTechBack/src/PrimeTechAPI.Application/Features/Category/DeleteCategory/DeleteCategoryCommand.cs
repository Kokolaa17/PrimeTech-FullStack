using MediatR;
using PrimeTechAPI.Application.Common;

namespace PrimeTechAPI.Application.Features.Category.DeleteCategory;

public record DeleteCategoryCommand(int Id) : IRequest<ApiResponse<string>>;