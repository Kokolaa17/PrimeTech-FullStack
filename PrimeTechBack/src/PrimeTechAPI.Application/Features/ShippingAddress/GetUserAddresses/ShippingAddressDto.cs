using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Features.ShippingAddress.GetUserAddresses;

public record ShippingAddressDto(
    int Id,
    string Street,
    string City,
    string Country,
    string ZipCode
);
