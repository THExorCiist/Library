namespace Application.Features.BookFeatures.Commands.CreateBook
{
    public class CreateBookDto
    {
        public string Name { get; set; }
        public string Author { get; set; }
        public string Publisher { get; set; }
        public string Genre { get; set; }
        public DateOnly PublicationDate { get; set; }
    }
}
