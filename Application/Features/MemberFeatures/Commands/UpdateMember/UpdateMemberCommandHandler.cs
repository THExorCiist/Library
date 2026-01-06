using Application.Interfaces;
using Domain.Interfaces;
using Domain.Models;
using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.MemberFeatures.Commands.UpdateMember;

public class UpdateMemberCommandHandler : IRequestHandler<UpdateMemberCommand>
{
    private readonly IMemberRepository _memberRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateMemberCommandHandler(IMemberRepository memberRepository, IUnitOfWork unitOfWork)
    {
        _memberRepository = memberRepository;
        _unitOfWork = unitOfWork;
    }
    public async Task Handle(UpdateMemberCommand request, CancellationToken cancellationToken)
    {
        var member = await _memberRepository.GetByIdAsync(request.Id, cancellationToken);
        if (member == null)
        {
            throw new InvalidOperationException("عضوی با این شناسه یافت نشد.");
        }

        var duplicate = await _memberRepository.GetByPhoneNumberAsync(request.PhoneNumber, cancellationToken);
        if (duplicate != null && duplicate.Id != request.Id)
        {
            throw new InvalidOperationException("شماره تلفن قبلاً برای عضو دیگری ثبت شده است.");
        }

        member.Update(
            request.Name,
            request.LastName, 
            request.DateOfBirth, 
            request.PhoneNumber,
            request.EmailAddress
            );
        _memberRepository.Update(member);
        await _unitOfWork.SaveChangeAsync(cancellationToken);
    }
}
