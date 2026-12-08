using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.ShippingAddress.GetUserAddresses;
public class GetUserAddressesHandler : IRequestHandler<GetUserAddressesQuery, ApiResponse<List<ShippingAddressDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetUserAddressesHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<List<ShippingAddressDto>>> Handle(GetUserAddressesQuery request, CancellationToken cancellationToken)
    {
        var addresses = await _context.ShippingAddresses
            .Where(a => a.UserId == request.UserId)
            .Select(a => new ShippingAddressDto(a.Id, a.Street, a.City, a.Country, a.ZipCode))
            .ToListAsync(cancellationToken);

        return ApiResponse<List<ShippingAddressDto>>.Ok(addresses, "Addresses retrieved successfully.");
    }
}
