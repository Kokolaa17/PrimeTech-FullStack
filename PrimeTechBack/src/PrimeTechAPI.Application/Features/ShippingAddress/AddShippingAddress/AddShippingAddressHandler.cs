using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.ShippingAddress.AddShippingAddress;

public class AddShippingAddressHandler : IRequestHandler<AddShippingAddressCommand, ApiResponse<int>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<AddShippingAddressCommand> _validator;

    public AddShippingAddressHandler(IApplicationDbContext context, IValidator<AddShippingAddressCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<ApiResponse<int>> Handle(AddShippingAddressCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
            return ApiResponse<int>.Fail(string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));

        var userExists = await _context.Users.AnyAsync(u => u.Id == request.UserId, cancellationToken);
        if (!userExists)
            return ApiResponse<int>.Fail("User not found.");

        var address = PrimeTechAPI.Domain.Entities.ShippingAddress.Create(
            request.UserId,
            request.Street,
            request.City,
            request.Country,
            request.ZipCode
        );

        _context.ShippingAddresses.Add(address);
        await _context.SaveChangesAsync(cancellationToken);

        return ApiResponse<int>.Ok(address.Id, "Shipping address added successfully.");
    }
}

