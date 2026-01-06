using Domain.Interfaces;
using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.BorrowFeatures.Queries.GetBorrowById;

public class GetBorrowByIdQueryHandler : IRequestHandler<GetBorrowByIdQuery, GetBorrowByIdDto>
{
    private readonly IBorrowRepository _borrowRepository;

    public GetBorrowByIdQueryHandler(IBorrowRepository borrowRepository)
    {
        _borrowRepository = borrowRepository;
    }


    public async Task<GetBorrowByIdDto> Handle(GetBorrowByIdQuery request, CancellationToken cancellationToken)
    {
        var borrow=await _borrowRepository.GetByIdAsync(request.Id, cancellationToken);
        if (borrow == null)
            throw new KeyNotFoundException("رکورد امانت مورد نظر یافت نشد");

        return borrow.Adapt<GetBorrowByIdDto>();
    }
}
