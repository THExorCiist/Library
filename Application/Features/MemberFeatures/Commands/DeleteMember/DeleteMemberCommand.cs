using MediatR;

namespace Application.Features.MemberFeatures.Commands.DeleteMember;

public record DeleteMemberCommand(int Id) : IRequest<bool>;
