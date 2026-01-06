using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.BorrowFeatures.Queries.GetBorrowById;

public record GetBorrowByIdQuery(int Id) : IRequest<GetBorrowByIdDto>;

