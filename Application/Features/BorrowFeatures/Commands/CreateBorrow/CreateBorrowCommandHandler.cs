using Application.Interfaces;
using Domain.Interfaces;
using Domain.Models;
using MediatR;

namespace Application.Features.BorrowFeatures.Commands.CreateBorrow;

public class CreateBorrowCommandHandler : IRequestHandler<CreateBorrowCommand, int>
{
    private readonly IBorrowRepository _borrowRepository;
    private readonly IBookRepository _bookRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateBorrowCommandHandler(IBorrowRepository borrowRepository, IBookRepository bookRepository, IMemberRepository memberRepository, IUnitOfWork unitOfWork)
    {
        _borrowRepository = borrowRepository;
        _bookRepository = bookRepository;
        _memberRepository = memberRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<int> Handle(CreateBorrowCommand request, CancellationToken cancellationToken)
    {
        var member = await _memberRepository.GetByIdAsync(request.MemberId, cancellationToken);
        if (member == null)
            throw new InvalidOperationException("کاربر مورد نظر یافت نشد");

        var book = await _bookRepository.GetByIdAsync(request.BookId, cancellationToken);
        if (book == null)
            throw new InvalidOperationException("کتاب مورد نظر یافت نشد");

        if (!book.IsAvailable)
            throw new InvalidOperationException("این کتاب در حال حاضر قابل امانت دادن نیست");


        var borrow = Borrow.Create(request.MemberId, request.BookId);

         await _borrowRepository.AddAsync(borrow, cancellationToken);

        await _unitOfWork.SaveChangeAsync(cancellationToken);

        return borrow.Id;
    }
}