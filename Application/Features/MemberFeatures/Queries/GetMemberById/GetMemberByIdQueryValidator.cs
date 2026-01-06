using FluentValidation;

namespace Application.Features.MemberFeatures.Queries.GetMemberById;

public class GetMemberByIdQueryValidator : AbstractValidator<GetMemberByIdQuery>
{
    public GetMemberByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("شناسه عضو باید بزرگتر از صفر باشد")
            .LessThanOrEqualTo(int.MaxValue).WithMessage("شناسه عضو معتبر نیست");
    }
}
