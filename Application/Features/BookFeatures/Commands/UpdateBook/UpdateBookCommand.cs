using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.BookFeatures.Commands.UpdateBook;

public record class UpdateBookCommand(
    int Id,
    string Name,
    string Author,
    string Publisher,
    string Genre,
    DateOnly PublicationDate
    ) : IRequest;

