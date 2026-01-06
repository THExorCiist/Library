using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.BorrowFeatures.Commands.UpdateBorrow;

public class UpdateBorrowCommandValidator : AbstractValidator<UpdateBorrowCommand>
{
    public UpdateBorrowCommandValidator()
    {
        RuleFor(x=>x.Id)
            .GreaterThan(0)
            .WithMessage("شناسه امانت باید بزرگتر از صفر باشد");


        RuleFor(x => x.DueDate)
                 .NotEmpty()
                 .WithMessage("تاریخ سررسید باید مشخص باشد");

        RuleFor(x => x.BorrowDate)
                 .NotEmpty()
                 .WithMessage("تاریخ امانت باید مشخص باشد");
    }
}
