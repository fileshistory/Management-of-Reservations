using FluentValidation;
using MOR.Application.Models.Commands.Hall;

namespace MOR.Web.Validators;

public class CreateHallCommandValidator : AbstractValidator<CreateHallCommand>
{
    public CreateHallCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().NotNull();
        RuleFor(x => x.Capacity).NotNull().GreaterThan(0);
        RuleFor(x => x.HourPrice).NotNull().GreaterThan(0);
    }
}