using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.BorrowFeatures.Commands.DeleteBorrow;

public record class DeleteBorrowCommand(int Id) : IRequest
{
}
