using Application.Interfaces;
using Domain.Interfaces;
using MediatR;

namespace Application.Features.MemberFeatures.Commands.DeleteMember;

public class DeleteMemberCommandHandler : IRequestHandler<DeleteMemberCommand, bool>
{
    private readonly IMemberRepository _memberRepository;
    private readonly IUnitOfWork _unitOfWork;
    public DeleteMemberCommandHandler(IMemberRepository memberRepository, IUnitOfWork unitOfWork)
    {
        _memberRepository = memberRepository;
        _unitOfWork = unitOfWork;
    }
    public async Task<bool> Handle(DeleteMemberCommand request, CancellationToken cancellationToken)
    {
       
        var member = await _memberRepository.GetByIdAsync(request.Id, cancellationToken);
        if (member == null)
        {
            throw new InvalidOperationException("عضوی با این شناسه یافت نشد.");
        }

        _memberRepository.Remove(member);
        await _unitOfWork.SaveChangeAsync(cancellationToken);

        return true;
    }
}
