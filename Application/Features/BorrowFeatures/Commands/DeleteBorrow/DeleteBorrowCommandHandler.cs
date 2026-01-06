using Application.Interfaces;
using Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.BorrowFeatures.Commands.DeleteBorrow;

public class DeleteBorrowCommandHandler : IRequestHandler<DeleteBorrowCommand>
{
    private readonly IBorrowRepository _borrowRepository;
    private readonly IBookRepository _bookRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteBorrowCommandHandler(IBorrowRepository borrowRepository, IBookRepository bookRepository, IUnitOfWork unitOfWork)
    {
        _borrowRepository = borrowRepository;
        _bookRepository = bookRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteBorrowCommand request, CancellationToken cancellationToken)
    {
        var borrow = await _borrowRepository
              .GetByIdAsync(request.Id, cancellationToken);

        if (borrow is null)
            throw new InvalidOperationException("رکورد امانت یافت نشد");

        var book = await _bookRepository
            .GetByIdAsync(borrow.BookId, cancellationToken);

        if (book is null)
            throw new InvalidOperationException("کتاب مرتبط یافت نشد");

        borrow.Return();
        book.MarkAsAvailable();

        _borrowRepository.Remove(borrow);

        await _unitOfWork.SaveChangeAsync();
    }
}




