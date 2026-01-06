namespace Domain.Models;

public class Borrow
{
    public int Id { get; private set; }
    public DateOnly DueDate { get; private set; }
    public DateOnly? ReturnDate { get; private set; }
    public DateOnly BorrowDate { get; private set; }
    public int DaysLate { get; private set; }

    //RelationShips
    public int MemberId { get; private set; }
    public Member Member { get; private set; }

    public int BookId { get; private set; }
    public Book Book { get; private set; }


    //Methods
    public static Borrow Create(int memberId, int bookId)
    {
        return new Borrow
        {
            MemberId = memberId,
            BookId = bookId,
            BorrowDate = DateOnly.FromDateTime(DateTime.Now),
            DueDate = DateOnly.FromDateTime(DateTime.Now.AddDays(15)),
            ReturnDate = null
        };
    }
    public void UpdateDates(DateOnly borrowDate, DateOnly dueDate)
    {
        if (dueDate < borrowDate)
            throw new InvalidOperationException("تاریخ سررسید نمی‌تواند قبل از تاریخ امانت باشد");

        if (dueDate < DateOnly.FromDateTime(DateTime.Now))
            throw new InvalidOperationException("تاریخ سررسید نمی‌تواند در گذشته باشد");

        BorrowDate = borrowDate;
        DueDate = dueDate;
    }

    public void Return()
    {
        if (ReturnDate is not null)
            throw new InvalidOperationException("این کتاب قبلاً بازگردانده شده");

        ReturnDate = DateOnly.FromDateTime(DateTime.Now);
    }
}