using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.BorrowFeatures.Commands.CreateBorrow;

public record class CreateBorrowCommand(
       int MemberId,
       int BookId 
    ) :IRequest<int>
{
}
