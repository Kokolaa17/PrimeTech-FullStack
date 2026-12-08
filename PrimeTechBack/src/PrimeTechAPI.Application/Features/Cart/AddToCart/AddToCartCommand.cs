using MediatR;
using PrimeTechAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public record AddToCartCommand(int UserId, int ProductId, int Quantity) : IRequest<ApiResponse<int>>;
