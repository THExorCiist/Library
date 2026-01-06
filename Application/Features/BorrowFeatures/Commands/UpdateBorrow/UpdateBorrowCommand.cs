using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.BorrowFeatures.Commands.UpdateBorrow;

public record class UpdateBorrowCommand(
        int Id ,
        DateOnly DueDate ,
        DateOnly BorrowDate 
    ) : IRequest
{
}
