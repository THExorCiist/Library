using Application.Features.BookFeatures.Queries.GetAllBooks;
using Application.Features.BookFeatures.Queries.GetBookById;
using Domain.Models;
using Mapster;

namespace Application.Common.Mapping;

public class BookMappingConfig
{
    public static void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Book, GetAllBookDto>();
        config.NewConfig<Book, GetBookByIdDto>();
    }
}
