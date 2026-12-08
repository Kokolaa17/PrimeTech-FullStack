using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PrimeTechAPI.Application.Abstraction;
using PrimeTechAPI.Application.Common;

namespace PrimeTechAPI.Application.Features.Order.ChangeOrderStatus;

public class ChangeOrderStatusHandler : IRequestHandler<ChangeOrderStatusCommand, ApiResponse<string>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<ChangeOrderStatusCommand> _validator;

    public ChangeOrderStatusHandler(IApplicationDbContext context, IValidator<ChangeOrderStatusCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<ApiResponse<string>> Handle(ChangeOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            return ApiResponse<string>.Fail($"Validation failed: {errors}");
        }

        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == request.Id, cancellationToken);

        if (order is null)
            return ApiResponse<string>.Fail($"Order with ID {request.Id} not found.");

        // Need a method on Order to update status
        order.ChangeStatus(request.NewStatus);

        await _context.SaveChangesAsync(cancellationToken);

        return ApiResponse<string>.Ok(order.Id.ToString(), "Order status updated successfully.");
    }
}