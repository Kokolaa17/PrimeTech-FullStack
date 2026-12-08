using MediatR;
using PrimeTechAPI.Application.Common;


namespace PrimeTechAPI.Application.Features.ShippingAddress.GetUserAddresses;
public record GetUserAddressesQuery(int UserId) : IRequest<ApiResponse<List<ShippingAddressDto>>>;
