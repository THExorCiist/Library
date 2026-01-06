using Application.Interfaces;
using Domain.Interfaces;
using Domain.Models;
using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.BookFeatures.Commands.UpdateBook;

public class UpdateBookCommandHandler : IRequestHandler<UpdateBookCommand>
{
    private readonly IBookRepository _bookRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateBookCommandHandler(IBookRepository bookRepository, IUnitOfWork unitOfWork)
    {
        _bookRepository = bookRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateBookCommand request, CancellationToken cancellationToken)
    {
        var book=await _bookRepository.GetByIdAsync(request.Id,cancellationToken);
        if (book == null)
            throw new KeyNotFoundException("کتاب مورد نظر پیدا نشد");

        book.UpdateInfo(
            request.Name,
            request.Author,
            request.Publisher,
            request.Genre,
            request.PublicationDate
        );

        _bookRepository.Update(book);
        await _unitOfWork.SaveChangeAsync(cancellationToken);
    }
}
