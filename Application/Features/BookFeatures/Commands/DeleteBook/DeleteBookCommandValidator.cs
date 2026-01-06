using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.BookFeatures.Commands.DeleteBook;

public class DeleteBookCommandValidator:AbstractValidator<DeleteBookCommand>
{
    public DeleteBookCommandValidator()
    {
        RuleFor(x=>x.Id)
            .GreaterThan(0).WithMessage("شناسه کتاب باید بزرگتر از صفر باشد");
    }
}
