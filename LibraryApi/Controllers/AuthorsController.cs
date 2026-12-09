using LibraryApi.Data;
using LibraryApi.Dtos;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace LibraryApi.Controllers
{
    [ApiController]
    [Route("api/Authors")]
    public class AuthorsController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public AuthorsController(LibraryDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetAuthors()
        { 
            var authors = await _context.Authors.Select(s => new AuthorDto
            {
                Id = s.Id,
                Name = s.Name,
                Country = s.Country,
                Books = s.Books.Select(b => new BookSummaryDto
                {
                    Title = b.Title,
                    PublishedYear = b.PublishedYear
                }).ToList()
            }).ToListAsync();

            

            return Ok(authors);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAuthorById(int id)
        {
            var author = await _context.Authors.Where(a => a.Id == id).Select(s => new AuthorDto
            {
                Id = s.Id,
                Name = s.Name,
                Country = s.Country,
                Books = s.Books.Select(b => new BookSummaryDto
                {
                    Title = b.Title,
                    PublishedYear = b.PublishedYear
                }).ToList()
            }).FirstOrDefaultAsync();
            if (author == null)
            {
                return NotFound();
            }
            return Ok(author);
        }
        [HttpPost]
        public async Task<IActionResult> CreateAuthor([FromBody] CreateAuthorDto createAuthorDto)
        {
            var  author = new Author
            {
                Name = createAuthorDto.Name,
                Country = createAuthorDto.Country
            };
            _context.Authors.Add(author);
            await _context.SaveChangesAsync();
            var authorDto = new AuthorDto
            {
                Id = author.Id,
                Name = author.Name,
                Country = author.Country,
                
            };
            return CreatedAtAction(nameof(GetAuthorById), new { id = author.Id }, authorDto);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAuthor(int id, [FromBody] UpdateAuthorDto updateAuthorDto)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null)
            {
                return NotFound();
            }
            author.Name = updateAuthorDto.Name;
            author.Country = updateAuthorDto.Country;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null)
            {
                return NotFound();
            }
            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
