using MediatR;
using PrimeTechAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.Product.AddProductReview;

public record AddReviewCommand(
    int ProductId,
    int UserId,
    string UserName,
    string Comment,
    int Rating) : IRequest<ApiResponse<int>>;
