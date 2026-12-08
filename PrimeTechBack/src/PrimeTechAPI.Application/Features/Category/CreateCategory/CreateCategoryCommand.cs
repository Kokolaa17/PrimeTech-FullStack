using MediatR;
using PrimeTechAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Category.CreateCategory;

public record CreateCategoryCommand(
    string Name,
    string? Image
) : IRequest<ApiResponse<string>>;
