using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.BorrowFeatures.Commands.CreateBorrow;

public class CreateBorrowCommandValidator : AbstractValidator<CreateBorrowCommand>
{
    public CreateBorrowCommandValidator()
    {
        RuleFor(x => x.BookId)
            .GreaterThan(0)
            .WithMessage("شناسه کتاب باید بزرگ تر از صفر باشد");
        RuleFor(x=>x.MemberId) 
            .GreaterThan(0)
            .WithMessage("شناسه کاربر باید بزرگ تر از صفر باشد");
    }
}
