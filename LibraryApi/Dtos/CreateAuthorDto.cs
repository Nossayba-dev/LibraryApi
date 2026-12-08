namespace LibraryApi.Dtos
{
    public class CreateAuthorDto
    {
        public required string Name { get; set; }
        public string? Country { get; set; }
    }
    
}
