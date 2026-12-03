using EnterpriseOrderManagementSystem.Application.Features.Payments.Queries;
using FluentValidation;

namespace EnterpriseOrderManagementSystem.Application.Validators.Payments;

public sealed class GetPaymentsQueryValidator
    : AbstractValidator<GetPaymentsQuery>
{
    public GetPaymentsQueryValidator()
    {
        RuleFor(x => x.Pagination)
            .NotNull()
            .SetValidator(new PaginationRequestValidator());
    }
}
