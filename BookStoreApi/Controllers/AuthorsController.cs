using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookStoreApi.Data;
using BookStoreApi.Models;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("api/authors")]
public class AuthorsController : ControllerBase
{
    private readonly AppDbContext _context;

    public AuthorsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/authors
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Author>>> GetAuthors()
    {
        return await _context.Authors.ToListAsync();
    }

    // GET: api/authors/{authorId}/books (Nested Association Routing)
    [HttpGet("{authorId:int}/books")]
    public async Task<ActionResult<IEnumerable<Book>>> GetBooksByAuthor(int authorId)
    {
        var authorExists = await _context.Authors.AnyAsync(a => a.Id == authorId);
        if (!authorExists)
        {
            return NotFound(new { message = $"Author with ID {authorId} not found." });
        }

        var books = await _context.Books.Where(b => b.AuthorId == authorId).ToListAsync();
        return Ok(books);
    }
}