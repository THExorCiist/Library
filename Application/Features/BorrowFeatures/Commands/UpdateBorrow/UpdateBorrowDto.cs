namespace Application.Features.BorrowFeatures.Commands.UpdateBorrow
{
    public class UpdateBorrowDto
    {
        public DateOnly DueDate { get; set; }
        public DateOnly BorrowDate { get; set; }
    }
}
