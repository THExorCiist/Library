using Application.Features.MemberFeatures.Queries.GetAllMembers;
using Application.Features.MemberFeatures.Queries.GetMemberById;
using Domain.Models;
using Mapster;

namespace Application.Common.Mapping;

public static class MemberMappingConfig
{
    public static void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Member, GetAllMemberDto>();
        config.NewConfig<Member, GetMemberByIdDto>();
    }
}
