using MediatR;
using PrimeTechAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Product.GetProductByCategory;

public record GetProductByCategoryQuery(int CategoryId) : IRequest<ApiResponse<List<ProductDto>>>;
