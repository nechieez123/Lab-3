using IlokaLab3_API.Data;
using IlokaLab3_API.Models;
using IlokaLab3_API.Data;
using IlokaLab3_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading;

namespace llokaLab3_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorsController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Synchronization primitives
        private static readonly object _lockObj = new object();
        private static readonly Mutex _mutex = new Mutex();
        private static readonly Semaphore _semaphore = new Semaphore(3, 3);
        private static int _requestCount = 0;
        private static readonly object _counterLock = new object();

        public AuthorsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/authors
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            lock (_counterLock)
            {
                _requestCount++;
                Console.WriteLine($"[MONITOR] Request count: {_requestCount}");
            }

            var authors = await _context.Authors
                .Include(a => a.Books)
                .ToListAsync();

            return Ok(authors);
        }

        // GET: api/authors/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            _semaphore.WaitOne();
            try
            {
                Console.WriteLine($"[SEMAPHORE] Thread {Thread.CurrentThread.ManagedThreadId} processing GET {id}");

                var author = await _context.Authors
                    .Include(a => a.Books)
                    .FirstOrDefaultAsync(a => a.Id == id);

                if (author == null)
                    return NotFound();

                Thread.Sleep(100);

                return Ok(author);
            }
            finally
            {
                _semaphore.Release();
                Console.WriteLine($"[SEMAPHORE] Thread {Thread.CurrentThread.ManagedThreadId} released");
            }
        }

        // POST: api/authors
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Author author)
        {
            lock (_lockObj)
            {
                Console.WriteLine($"[MONITOR] Creating author: {author.Name}");
            }

            _context.Authors.Add(author);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = author.Id }, author);
        }

        // PUT: api/authors/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Author author)
        {
            _mutex.WaitOne();
            try
            {
                Console.WriteLine($"[MUTEX] Updating author {id}");

                if (id != author.Id)
                    return BadRequest();

                var existing = await _context.Authors.FindAsync(id);
                if (existing == null)
                    return NotFound();

                existing.Name = author.Name;
                existing.Email = author.Email;
                existing.BirthDate = author.BirthDate;
                existing.Country = author.Country;

                await _context.SaveChangesAsync();

                return Ok(existing);
            }
            finally
            {
                _mutex.ReleaseMutex();
                Console.WriteLine($"[MUTEX] Updated author {id} released");
            }
        }

        // DELETE: api/authors/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (_semaphore.WaitOne(5000))
            {
                try
                {
                    Console.WriteLine($"[SEMAPHORE] Deleting author {id}");

                    var author = await _context.Authors.FindAsync(id);
                    if (author == null)
                        return NotFound();

                    _context.Authors.Remove(author);
                    await _context.SaveChangesAsync();
                    return NoContent();
                }
                finally
                {
                    _semaphore.Release();
                }
            }
            else
            {
                Console.WriteLine("[SEMAPHORE] Timeout - could not acquire semaphore");
                return StatusCode(503, "Server busy, try again later");
            }
        }

        // GET: api/authors/{id}/books
        [HttpGet("{id}/books")]
        public async Task<IActionResult> GetBooksByAuthor(int id)
        {
            int currentCount;
            lock (_counterLock)
            {
                currentCount = _requestCount;
            }

            Console.WriteLine($"[MONITOR] Total requests so far: {currentCount}");

            var books = await _context.Books
                .Where(b => b.AuthorId == id)
                .ToListAsync();

            if (!books.Any())
                return NotFound($"No books found for author {id}");

            return Ok(books);
        }

        // GET: api/authors/stats/requests
        [HttpGet("stats/requests")]
        public IActionResult GetRequestStats()
        {
            lock (_counterLock)
            {
                return Ok(new { TotalRequests = _requestCount });
            }
        }
    }
}