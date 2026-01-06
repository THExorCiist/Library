namespace Application.Features.BookFeatures.Commands.UpdateBook
{
    public class UpdateBookDto
    {
        public string Name { get; set; }
        public string Author { get; set; }
        public string Publisher { get; set; }
        public string Genre { get; set; }
        public DateOnly PublicationDate { get; set; }
    }
}
