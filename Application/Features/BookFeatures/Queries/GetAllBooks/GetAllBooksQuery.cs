using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.BookFeatures.Queries.GetAllBooks;

public record GetAllBooksQuery() : IRequest<IEnumerable<GetAllBookDto>>;

    

