using EnterpriseOrderManagementSystem.Application.Features.Products.Queries;
using FluentValidation;

namespace EnterpriseOrderManagementSystem.Application.Validators.Products;

public sealed class GetProductsQueryValidator
    : AbstractValidator<GetProductsQuery>
{
    public GetProductsQueryValidator()
    {
        RuleFor(x => x.Pagination)
            .NotNull()
            .SetValidator(new PaginationRequestValidator());
    }
}