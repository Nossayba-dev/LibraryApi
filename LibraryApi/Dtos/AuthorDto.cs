namespace LibraryApi.Dtos
{
    public class AuthorDto
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public string? Country { get; set; }
        public List<BookSummaryDto> Books { get; set; } = new List<BookSummaryDto>();
    }
}
