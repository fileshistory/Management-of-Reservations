using FluentValidation;
using MOR.Application.Models.Queries;

namespace MOR.Web.Validators;

public class GetHallsQueryValidator : AbstractValidator<GetHallsQuery>
{
    public GetHallsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PerPage).GreaterThan(0);
        RuleFor(x => x.Capacity).GreaterThan(0);
        RuleFor(x => x.StartTime).LessThan(x => x.EndTime);
        RuleFor(x => x.EndTime).GreaterThan(x => x.StartTime);
    }
}