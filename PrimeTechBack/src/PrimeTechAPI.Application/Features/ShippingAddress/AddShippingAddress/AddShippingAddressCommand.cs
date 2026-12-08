using MediatR;
using PrimeTechAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.ShippingAddress.AddShippingAddress;

public record AddShippingAddressCommand(
    int UserId,
    string Street,
    string City,
    string Country,
    string ZipCode
) : IRequest<ApiResponse<int>>;
