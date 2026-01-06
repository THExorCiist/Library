using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.BookFeatures.Commands.DeleteBook;

public record class DeleteBookCommand(int Id):IRequest<bool>
{
}
