using Application.Features.BorrowFeatures.Commands.CreateBorrow;
using Application.Features.BorrowFeatures.Commands.UpdateBorrow;
using Application.Features.BorrowFeatures.Queries.GetAllBorrows;
using Application.Features.BorrowFeatures.Queries.GetBorrowById;
using Domain.Models;
using Mapster;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Mapping;

public static class BorrowMappingConfig
{
    public static void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Book, GetAllBorrowDto>();
        config.NewConfig<Book, GetBorrowByIdDto>();
    }
}

