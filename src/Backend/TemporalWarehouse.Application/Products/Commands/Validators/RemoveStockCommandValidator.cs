using FluentValidation;

namespace TemporalWarehouse.Application.Products.Commands.Validators;

public sealed class RemoveStockCommandValidator : AbstractValidator<RemoveStockCommand>
{
    public RemoveStockCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty();

        RuleFor(x => x.Quantity)
            .GreaterThan(0);

        RuleFor(x => x.OccurredAt)
            .LessThanOrEqualTo(DateTimeOffset.UtcNow.AddMinutes(1));
    }
}


