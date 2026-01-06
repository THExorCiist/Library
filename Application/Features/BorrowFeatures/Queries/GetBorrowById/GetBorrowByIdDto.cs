namespace Application.Features.BorrowFeatures.Queries.GetBorrowById;

public class GetBorrowByIdDto
{
    public int MemberId { get; set; }
    public int BookId { get; set; }
    public DateOnly BorrowDate { get; set; }
    public DateOnly DueDate { get; set; }
    public DateOnly? ReturnDate { get; set; }
}
