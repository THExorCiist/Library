using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Helper;

public class ResultObject<T>
{
    public bool Status { get; set; }
    public string? ErrorMessage { get; set; }
    public T? Value { get; set; }
}
