using EnterpriseOrderManagementSystem.Application.Features.Orders.Queries;
using FluentValidation;

namespace EnterpriseOrderManagementSystem.Application.Validators.Orders;

public sealed class GetOrdersQueryValidator
    : AbstractValidator<GetOrdersQuery>
{
    public GetOrdersQueryValidator()
    {
        RuleFor(x => x.Pagination)
            .NotNull()
            .SetValidator(new PaginationRequestValidator());
    }
}
