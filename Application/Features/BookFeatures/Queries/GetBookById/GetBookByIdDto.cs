namespace Application.Features.BookFeatures.Queries.GetBookById;

public class GetBookByIdDto
{
    public string Name { get; set; }
    public string Author { get; set; }
    public string Publisher { get; set; }
    public string Genre { get; set; }
    public DateOnly PublicationDate { get; set; }
    public bool IsAvailable { get; set; }
}
