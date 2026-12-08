using MediatR;
using PrimeTechAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.User.DepositBalance;

public record DepositBalanceCommand(int id, decimal amount) : IRequest<ApiResponse<string>>;

