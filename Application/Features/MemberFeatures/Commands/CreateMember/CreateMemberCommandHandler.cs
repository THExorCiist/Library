using Application.Interfaces;
using Domain.Interfaces;
using Domain.Models;
using MediatR;

namespace Application.Features.MemberFeatures.Commands.CreateMember;

public class CreateMemberCommandHandler : IRequestHandler<CreateMemberCommand, int>
{
    private readonly IMemberRepository _memberRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateMemberCommandHandler(IMemberRepository memberRepository, IUnitOfWork unitOfWork)
    {
        _memberRepository = memberRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<int> Handle(CreateMemberCommand request, CancellationToken cancellationToken)
    {
        var exists = await _memberRepository.ExistsByPhoneNumberAsync(request.PhoneNumber, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("عضوی با این شماره تلفن قبلاً ثبت شده است.");
        }

       var member= Member.Create(
            request.Name,
            request.LastName,
            request.EmailAddress,
            request.DateOfBirth,
            request.PhoneNumber
            );

        await _memberRepository.AddAsync(member, cancellationToken);
        await _unitOfWork.SaveChangeAsync(cancellationToken);

        return member.Id;
    }
}
