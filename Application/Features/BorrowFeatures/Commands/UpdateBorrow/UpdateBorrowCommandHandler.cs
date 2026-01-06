using Application.Interfaces;
using Domain.Interfaces;
using MediatR;

namespace Application.Features.BorrowFeatures.Commands.UpdateBorrow;

public class UpdateBorrowCommandHandler : IRequestHandler<UpdateBorrowCommand>
{
    private readonly IBorrowRepository _borrowRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateBorrowCommandHandler(IBorrowRepository borrowRepository, IUnitOfWork unitOfWork)
    {
        _borrowRepository = borrowRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateBorrowCommand request, CancellationToken cancellationToken)
    {
        var borrow = await _borrowRepository
            .GetByIdAsync(request.Id, cancellationToken);

        if (borrow is null)
            throw new InvalidOperationException("رکورد امانت یافت نشد");

        borrow.UpdateDates(
            request.BorrowDate,
            request.DueDate);

        await _unitOfWork.SaveChangeAsync(cancellationToken);
    }
}
