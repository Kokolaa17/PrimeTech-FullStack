using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.ShippingAddress.DeleteShippingAddress;

public class DeleteShippingAddressHandler : IRequestHandler<DeleteShippingAddressCommand, ApiResponse<bool>>
{
    private readonly IApplicationDbContext _context;

    public DeleteShippingAddressHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<bool>> Handle(DeleteShippingAddressCommand request, CancellationToken cancellationToken)
    {
        var address = await _context.ShippingAddresses
            .FirstOrDefaultAsync(a => a.Id == request.AddressId && a.UserId == request.UserId, cancellationToken);

        if (address is null)
            return ApiResponse<bool>.Fail("Shipping address not found.");

        _context.ShippingAddresses.Remove(address);
        await _context.SaveChangesAsync(cancellationToken);

        return ApiResponse<bool>.Ok(true, "Shipping address deleted successfully.");
    }
}

