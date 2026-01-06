using Domain.Interfaces;
using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.BookFeatures.Queries.GetBookById;

public class GetBookByIdQueryHandler : IRequestHandler<GetBookByIdQuery, GetBookByIdDto>
{
    private readonly IBookRepository _bookRepository;
    public GetBookByIdQueryHandler(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<GetBookByIdDto> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
    {
        var book=await _bookRepository.GetByIdAsync(request.Id, cancellationToken);

        if (book is null)
            throw new KeyNotFoundException("کتاب مورد نظر یافت نشد");

        return book.Adapt<GetBookByIdDto>();

    }
}
