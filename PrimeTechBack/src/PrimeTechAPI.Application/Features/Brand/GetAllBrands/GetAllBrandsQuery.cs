
using MediatR;
using PrimeTechAPI.Application.Common;
using PrimeTechAPI.Domain.Entities;

namespace PrimeTechAPI.Application.Features.Brand.GetAllBrands;

public record GetAllBrandsQuery() : IRequest<ApiResponse<List<PrimeTechAPI.Domain.Entities.Brand>>>;