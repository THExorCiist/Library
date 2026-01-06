namespace Domain.Models;

public class Member
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string LastName { get; private set; }
    public string EmailAddress { get; private set; }
    public string PhoneNumber { get; private set; }
    public DateOnly DateOfBirth { get; private set; }
    public DateTime RegisterationDate { get; private set; }

    //RelationShips
    public ICollection<Borrow> Borrows { get; private set; } = new List<Borrow>();
    //Methods
    public static Member Create(
       string name,
       string lastName,
       string emailAddress,
       DateOnly dateOfBirth,
       string phoneNumber
       )
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("نام الزامی است");
        if (string.IsNullOrWhiteSpace(lastName))
            throw new InvalidOperationException("نام خانوادگی الزامی است");
        if (string.IsNullOrWhiteSpace(emailAddress))
            throw new InvalidOperationException(" آدرس ایمیل الزامی است");
        if (dateOfBirth > DateOnly.FromDateTime(DateTime.Now))
        {
            throw new InvalidOperationException("تاریخ تولد نمی‌تواند در آینده باشد");
        }
        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new InvalidOperationException("شماره همراه الزامی است");

        return new Member
        {
            Name = name,
            LastName= lastName,
            EmailAddress = emailAddress,
            DateOfBirth=dateOfBirth,
            PhoneNumber = phoneNumber,
            RegisterationDate=DateTime.Now,
        };
    }

    public void Update(
         string name,
         string lastName,
         DateOnly dateOfBirth,
         string phoneNumber,
         string emailAddress
        )
    {   
        Name = name;
        LastName = lastName;
        DateOfBirth= dateOfBirth;
        PhoneNumber= phoneNumber;
        EmailAddress = emailAddress;
    }

    public void BorrowBook(Book book)
    {
        // 1. چک تعداد Borrow فعال
        // 2. چک دیرکرد
        // 3. ساخت Borrow
        // 4. افزودن به Borrows
    }

}