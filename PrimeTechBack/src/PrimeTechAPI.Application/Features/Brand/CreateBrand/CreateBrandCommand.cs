
using MediatR;
using PrimeTechAPI.Application.Common;

namespace PrimeTechAPI.Application.Features.Brand.CreateBrand;

public record CreateBrandCommand(string name) : IRequest<ApiResponse<string>>;
