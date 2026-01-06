using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.BookFeatures.Queries.GetBookById;

public record GetBookByIdQuery(int Id) : IRequest<GetBookByIdDto>;
