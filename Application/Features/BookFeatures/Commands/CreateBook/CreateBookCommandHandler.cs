using Application.Interfaces;
using Domain.Helper;
using Domain.Interfaces;
using Domain.Models;
using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Application.Features.BookFeatures.Commands.CreateBook;

public class CreateBookCommandHandler : IRequestHandler<CreateBookCommand, ResultObject<int>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBookRepository _bookRepository;

    public CreateBookCommandHandler(IBookRepository bookRepository, IUnitOfWork unitOfWork)
    {
        _bookRepository = bookRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ResultObject<int>> Handle(CreateBookCommand request, CancellationToken cancellationToken)
    {
        var exists = await _bookRepository
             .ExistsAsync(request.Name, request.Author, request.Publisher, cancellationToken);
        if(exists)
        {
            return new ResultObject<int>
            {
                Status = false,
                ErrorMessage = "این کتاب قبلا ثبت شده است"
            };
        }

       var book= Book.Create(
            request.Name,
            request.Author,
            request.Publisher,
            request.Genre,
            request.PublicationDate
            );
        await _bookRepository.AddAsync(book);
        await _unitOfWork.SaveChangeAsync(cancellationToken);

        return new ResultObject<int>
        {
            Status = true,
            Value=book.Id
        };
    }
}