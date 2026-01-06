using Mapster;

namespace Application.Common.Mapping;

public static class MappingRegistrar
{
    public static TypeAdapterConfig RegisterAll()
    {
        var config = new TypeAdapterConfig();

        BookMappingConfig.Register(config);
        BorrowMappingConfig.Register(config);
        MemberMappingConfig.Register(config);

        return config;
    }

}
