using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.BookFeatures.Queries.GetBookById;

public class GetBookByIdQueryValidator:AbstractValidator<GetBookByIdQuery>
{
    public GetBookByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("شناسه کتاب باید معتبر باشد");
    }
}
