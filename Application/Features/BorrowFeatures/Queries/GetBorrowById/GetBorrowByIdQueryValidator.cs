using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.BorrowFeatures.Queries.GetBorrowById;

public class GetBorrowByIdQueryValidator : AbstractValidator<GetBorrowByIdQuery>
{
    public GetBorrowByIdQueryValidator()
    {
        RuleFor(x => x.Id)
                    .GreaterThan(0)
                    .WithMessage("شناسه امانت باید بزرگ‌تر از صفر باشد");
    }

}
