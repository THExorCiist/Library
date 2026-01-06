using Domain.Interfaces;
using Mapster;
using MediatR;

namespace Application.Features.MemberFeatures.Queries.GetMemberById;

public class GetMemberByIdQueryHandler : IRequestHandler<GetMemberByIdQuery, GetMemberByIdDto>
{
    private readonly IMemberRepository _memberRepository;

    public GetMemberByIdQueryHandler(IMemberRepository memberRepository)
    {
        _memberRepository = memberRepository;
    }
    public async Task<GetMemberByIdDto> Handle(GetMemberByIdQuery request, CancellationToken cancellationToken)
    {
        var member=await _memberRepository.GetByIdAsync(request.Id, cancellationToken);
        if (member == null)
        {
            throw new InvalidOperationException("عضوی با این شناسه یافت نشد.");
        }

        return member.Adapt<GetMemberByIdDto>();

    }
}
