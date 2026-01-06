using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.BookFeatures.Commands.CreateBook;

public class CreateBookCommandValidator : AbstractValidator<CreateBookCommand>
{
    public CreateBookCommandValidator()
    {
        RuleFor(x => x.Name)
           .NotEmpty().WithMessage("نام کتاب الزامی است")
           .MaximumLength(100).WithMessage("نام کتاب نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد");

        RuleFor(x => x.Author)
            .NotEmpty().WithMessage("نام نویسنده الزامی است")
            .MaximumLength(50).WithMessage("نام نویسنده نمی‌تواند بیشتر از ۵۰ کاراکتر باشد");

        RuleFor(x => x. PublicationDate)
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Now)).WithMessage("تاریخ انتشار نمی‌تواند در آینده باشد");

        RuleFor(x => x.Publisher)
            .NotEmpty().WithMessage("نام ناشر الزامی است")
            .MaximumLength(50).WithMessage("نام ناشر نمی‌تواند بیشتر از ۵۰ کاراکتر باشد");

        RuleFor(x => x.Genre)
            .NotEmpty().WithMessage("ژانر کتاب الزامی است")
            .MaximumLength(30).WithMessage("ژانر کتاب نمی‌تواند بیشتر از ۳۰ کاراکتر باشد");
    }
}
