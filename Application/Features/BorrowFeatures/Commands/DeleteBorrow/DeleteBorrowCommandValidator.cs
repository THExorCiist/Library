using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.BorrowFeatures.Commands.DeleteBorrow;

public class DeleteBorrowCommandValidator:AbstractValidator<DeleteBorrowCommand>
{
    public DeleteBorrowCommandValidator()
    {
        RuleFor(x => x.Id)
           .GreaterThan(0).WithMessage("شناسه امانت باید بزرگتر از صفر باشد");  

    }
}
