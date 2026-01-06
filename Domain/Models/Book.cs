namespace Domain.Models;

public class Book
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Genre { get; private set; }
    public string Author { get; private set; }
    public string Publisher { get; private set; }
    public DateOnly PublicationDate { get; private set; }
    public bool IsAvailable { get; private set; } = false;

    //RelationShips
    public ICollection<Borrow> Borrows { get; private set; } = new List<Borrow>();

    //Methods
    public void UpdateInfo(
      string name,
      string author,
      string publisher,
      string genre,
      DateOnly publicationDate)
    {
        Name = name;
        Author = author;
        Publisher = publisher;
        Genre = genre;
        PublicationDate = publicationDate;
    }
    public static Book Create(
       string name,
       string author,
       string publisher,
       string genre,
       DateOnly publicationDate)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("نام کتاب الزامی است");

        return new Book
        {
            Name = name,
            Author = author,
            Publisher = publisher,
            Genre = genre,
            PublicationDate = publicationDate,
            IsAvailable = true
        };
    }

    public void Borrow()
    {
        if (!IsAvailable)
            throw new InvalidOperationException("کتاب در دسترس نیست");

        IsAvailable = false;
    }
    public void MarkAsAvailable()
    {
        IsAvailable = true;
    }
}
