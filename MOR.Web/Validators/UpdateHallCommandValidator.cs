using FluentValidation;
using MOR.Application.Models.Commands.Hall;

namespace MOR.Web.Validators;

public class UpdateHallCommandValidator : AbstractValidator<UpdateHallCommand>
{
    public UpdateHallCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().NotNull();
        RuleFor(x => x.Capacity).GreaterThan(0);
        RuleFor(x => x.HourPrice).GreaterThan(0);

        RuleForEach(x => x.Services).ChildRules(extra =>
        {
            extra.RuleFor(x => x.Id).NotEmpty();
            extra.RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        });

        RuleFor(x => x.Services)
            .Must(extras => extras is null || extras.Select(x => x.Id).Distinct().Count() == extras.Count)
            .WithMessage("Services must not contain duplicate IDs.");
    }
}
