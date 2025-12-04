using FluentValidation;

namespace TemporalWarehouse.Application.Products.Commands.Validators;

public sealed class AddStockCommandValidator : AbstractValidator<AddStockCommand>
{
    public AddStockCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty();

        RuleFor(x => x.Quantity)
            .GreaterThan(0);

        RuleFor(x => x.OccurredAt)
            .LessThanOrEqualTo(DateTimeOffset.UtcNow.AddMinutes(1));
    }
}


