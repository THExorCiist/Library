using MediatR;

namespace Application.Features.BorrowFeatures.Queries.GetAllBorrows;

public record GetAllBorrowQuery() : IRequest<List<GetAllBorrowDto>>;

