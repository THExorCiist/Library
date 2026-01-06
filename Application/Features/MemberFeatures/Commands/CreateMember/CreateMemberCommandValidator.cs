using FluentValidation;

namespace Application.Features.MemberFeatures.Commands.CreateMember;

public class CreateMemberCommandValidator : AbstractValidator<CreateMemberCommand>
{
    public CreateMemberCommandValidator()
    {
        RuleFor(x => x.Name)
          .NotEmpty().WithMessage("نام الزامی است")
          .MaximumLength(100).WithMessage("نام نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("نام خانوادگی الزامی است")
            .MaximumLength(50).WithMessage("نام خانوادگی نمی‌تواند بیشتر از ۵۰ کاراکتر باشد");

        RuleFor(x => x.DateOfBirth)
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("تاریخ تولد معتبر نمیباشد");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("شماره همراه الزامی است")
            .MaximumLength(50).WithMessage(" تلفن همراه نمی‌تواند بیشتر از ۵۰ کاراکتر باشد");
    }
}
