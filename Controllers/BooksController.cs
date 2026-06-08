using IlokaLab3_API.Data;
using IlokaLab3_API.Models;
using IlokaLab3_API.Data;
using IlokaLab3_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace llokaLab3_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BooksController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/books
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var books = await _context.Books
                .Include(b => b.Author)
                .ToListAsync();
            return Ok(books);
        }

        // GET: api/books/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var book = await _context.Books
                .Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
                return NotFound();

            return Ok(book);
        }

        // POST: api/books
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
        }

        // PUT: api/books/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Book book)
        {
            if (id != book.Id)
                return BadRequest();

            var existing = await _context.Books.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.Title = book.Title;
            existing.Genre = book.Genre;
            existing.Pages = book.Pages;
            existing.Price = book.Price;
            existing.PublishedDate = book.PublishedDate;
            existing.AuthorId = book.AuthorId;

            await _context.SaveChangesAsync();

            return Ok(existing);
        }

        // DELETE: api/books/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return NotFound();

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/books/genre/{genre}
        [HttpGet("genre/{genre}")]
        public async Task<IActionResult> GetByGenre(string genre)
        {
            var books = await _context.Books
                .Where(b => b.Genre != null && b.Genre.ToLower() == genre.ToLower())
                .Include(b => b.Author)
                .ToListAsync();

            return Ok(books);
        }
    }
}