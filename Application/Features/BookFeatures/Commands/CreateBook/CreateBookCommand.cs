using Domain.Helper;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.BookFeatures.Commands.CreateBook;

public record CreateBookCommand(
    string Name,
    string Author,
    string Publisher,
    string Genre,
    DateOnly PublicationDate
) : IRequest<ResultObject<int>>;



