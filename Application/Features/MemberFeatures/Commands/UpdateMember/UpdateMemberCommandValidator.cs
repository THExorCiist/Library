using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.MemberFeatures.Commands.UpdateMember;

public class UpdateMemberCommandValidator : AbstractValidator<UpdateMemberCommand>
{
    public UpdateMemberCommandValidator()
    {
        RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("شناسه عضو باید بزرگتر از صفر باشد.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("نام الزامی است")
            .MaximumLength(100)
            .WithMessage("نام نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("نام خانوادگی الزامی است")
            .MaximumLength(50)
            .WithMessage("نام خانوادگی نمی‌تواند بیشتر از ۵۰ کاراکتر باشد");

        RuleFor(x => x.DateOfBirth)
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("تاریخ تولد معتبر نمی‌باشد");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .WithMessage("شماره همراه الزامی است")
            .MaximumLength(50)
            .WithMessage("شماره همراه نمی‌تواند بیشتر از ۵۰ کاراکتر باشد");

        RuleFor(x => x.EmailAddress)
            .NotEmpty()
            .WithMessage("ایمیل الزامی است")
            .MaximumLength(50)
            .WithMessage("ایمیل نمی‌تواند بیشتر از ۵۰ کاراکتر باشد");
    }
}
