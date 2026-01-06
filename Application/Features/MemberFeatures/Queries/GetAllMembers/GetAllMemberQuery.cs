using MediatR;

namespace Application.Features.MemberFeatures.Queries.GetAllMembers;

public record class GetAllMemberQuery : IRequest<List<GetAllMemberDto>>
{
}
