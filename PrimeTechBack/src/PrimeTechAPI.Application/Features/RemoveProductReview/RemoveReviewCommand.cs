using MediatR;
using PrimeTechAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.RemoveProductReview;

public record RemoveReviewCommand(
    int ProductId,
    int ReviewId,
    int UserId) : IRequest<ApiResponse<bool>>;
