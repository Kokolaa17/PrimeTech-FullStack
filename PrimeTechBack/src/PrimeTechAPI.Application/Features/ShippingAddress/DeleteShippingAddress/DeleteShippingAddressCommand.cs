using MediatR;
using PrimeTechAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.ShippingAddress.DeleteShippingAddress;

public record DeleteShippingAddressCommand(int AddressId, int UserId) : IRequest<ApiResponse<bool>>;
