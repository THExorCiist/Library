using Domain.Interfaces;
using Mapster;
using MediatR;


namespace Application.Features.BorrowFeatures.Queries.GetAllBorrows;

public class GetAllBorrowQueryHandler : IRequestHandler<GetAllBorrowQuery, List<GetAllBorrowDto>>
{

    private readonly IBorrowRepository _borrowRepository;

    public GetAllBorrowQueryHandler(IBorrowRepository borrowRepository)
    {
        _borrowRepository = borrowRepository;
    }

    public async Task<List<GetAllBorrowDto>> Handle(GetAllBorrowQuery request, CancellationToken cancellationToken)
    {
        var borrows= await _borrowRepository.GetAllAsync(cancellationToken);

        return borrows.Adapt<List<GetAllBorrowDto>>(); 
    }
}
