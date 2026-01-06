using Domain.Interfaces;
using Mapster;
using MediatR;

namespace Application.Features.MemberFeatures.Queries.GetAllMembers;

public class GetAllMemberQueryHandler : IRequestHandler<GetAllMemberQuery, List<GetAllMemberDto>>
{
    private readonly IMemberRepository _memberRepository;

    public GetAllMemberQueryHandler(IMemberRepository memberRepository)
    {
        _memberRepository = memberRepository;
    }
    async Task<List<GetAllMemberDto>> IRequestHandler<GetAllMemberQuery, List<GetAllMemberDto>>.Handle(GetAllMemberQuery request, CancellationToken cancellationToken)
    {
         var members=await _memberRepository.GetAllAsync(cancellationToken);    

         return members.Adapt<List<GetAllMemberDto>>();

    }
}
