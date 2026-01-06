using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces;

public interface IUnitOfWork
{
    Task SaveChangeAsync(CancellationToken ct = default);
}
