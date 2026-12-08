using MediatR;
using PrimeTechAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Brand.DeleteBrand;

public record DeleteBrandCommand(int Id) : IRequest<ApiResponse<string>>;