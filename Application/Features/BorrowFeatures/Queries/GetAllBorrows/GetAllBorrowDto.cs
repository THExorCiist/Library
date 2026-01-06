using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.BorrowFeatures.Queries.GetAllBorrows;

public class GetAllBorrowDto
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public int BookId { get; set; }
    public DateOnly BorrowDate { get; set; }
    public DateOnly DueDate { get; set; }
    public DateOnly? ReturnDate { get; set; }
}
