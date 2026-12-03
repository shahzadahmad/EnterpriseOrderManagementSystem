using EnterpriseOrderManagementSystem.Application.Features.Inventory.Commands;
using FluentValidation;

namespace EnterpriseOrderManagementSystem.Application.Validators.Inventory;

public sealed class CreateInventoryCommandValidator
    : AbstractValidator<CreateInventoryCommand>
{
    public CreateInventoryCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty()
            .WithMessage("Product ID is required.");

        RuleFor(x => x.WarehouseId)
            .NotEmpty()
            .WithMessage("Warehouse ID is required.");

        RuleFor(x => x.ReorderLevel)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Reorder level cannot be negative.");

        RuleFor(x => x.MaximumQuantity)
            .GreaterThan(0)
            .WithMessage("Maximum quantity must be greater than zero.");

        RuleFor(x => x.ReorderLevel)
            .LessThanOrEqualTo(x => x.MaximumQuantity)
            .WithMessage("Reorder level cannot exceed maximum quantity.");
    }
}