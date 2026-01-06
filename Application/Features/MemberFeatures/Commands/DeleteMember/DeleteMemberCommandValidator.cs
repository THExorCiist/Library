using FluentValidation;

namespace Application.Features.MemberFeatures.Commands.DeleteMember;

public class DeleteMemberCommandValidator:AbstractValidator<DeleteMemberCommand>
{
    public DeleteMemberCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("شناسه نامعتبر میباشد");
    }
}
