using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.MemberFeatures.Queries.GetMemberById;

public record class GetMemberByIdQuery(int Id) : IRequest<GetMemberByIdDto>
{
}
