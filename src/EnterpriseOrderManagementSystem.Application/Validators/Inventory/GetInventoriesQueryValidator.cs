using EnterpriseOrderManagementSystem.Application.Features.Inventory.Queries;
using FluentValidation;

namespace EnterpriseOrderManagementSystem.Application.Validators.Inventory;

public sealed class GetInventoriesQueryValidator
    : AbstractValidator<GetInventoriesQuery>
{
    public GetInventoriesQueryValidator()
    {
        RuleFor(x => x.Pagination)
            .NotNull()
            .SetValidator(new PaginationRequestValidator());
    }
}