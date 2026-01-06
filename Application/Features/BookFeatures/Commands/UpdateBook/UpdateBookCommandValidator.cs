using Domain.Interfaces;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.BookFeatures.Commands.UpdateBook;

public class UpdateBookCommandValidator : AbstractValidator<UpdateBookCommand>
{
    public UpdateBookCommandValidator(IBookRepository bookRepository)
    {
        var _bookRepository = bookRepository;

        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("شناسه کتاب باید معتبر باشد");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("نام کتاب الزامی است")
            .MaximumLength(100).WithMessage("نام کتاب نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد");

        RuleFor(x => x.Author)
            .NotEmpty().WithMessage("نام نویسنده الزامی است")
            .MaximumLength(50).WithMessage("نام نویسنده نمی‌تواند بیشتر از ۵۰ کاراکتر باشد");

        RuleFor(x => x.Publisher)
            .NotEmpty().WithMessage("نام ناشر الزامی است")
            .MaximumLength(50).WithMessage("نام ناشر نمی‌تواند بیشتر از ۵۰ کاراکتر باشد");

        RuleFor(x => x.Genre)
            .NotEmpty().WithMessage("ژانر کتاب الزامی است")
            .MaximumLength(30).WithMessage("ژانر کتاب نمی‌تواند بیشتر از ۳۰ کاراکتر باشد");
    }
}
