using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers.Api
{
    /// <summary>
    /// REST API for managing books in the library.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BooksController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves all books, optionally filtered by title, author name, or category.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetBooks(
            [FromQuery] string? title,
            [FromQuery] string? author,
            [FromQuery] int? categoryId)
        {
            var query = _context.Books
                .Include(b => b.Authors)
                .Include(b => b.Category)
                .Include(b => b.LibraryBranch)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(title))
                query = query.Where(b => b.Title.Contains(title));

            if (!string.IsNullOrWhiteSpace(author))
                query = query.Where(b => b.Authors.Any(a => a.Name.Contains(author)));

            if (categoryId.HasValue)
                query = query.Where(b => b.CategoryId == categoryId.Value);

            var result = await query.AsNoTracking().ToListAsync();
            return Ok(result);
        }

        /// <summary>
        /// Retrieves a single book by id.
        /// </summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Book>> GetBook(int id)
        {
            var book = await _context.Books
                .Include(b => b.Authors)
                .Include(b => b.Category)
                .Include(b => b.LibraryBranch)
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.BookId == id);

            if (book == null) return NotFound();
            return Ok(book);
        }

        /// <summary>
        /// Creates a new book.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Book>> CreateBook([FromBody] Book book)
        {
            if (await _context.Books.AnyAsync(b => b.Barcode == book.Barcode))
            {
                return BadRequest("Barcode already in use");
            }

            var barcodeUsed = await _context.Books.AnyAsync(b => b.Barcode == book.Barcode);
            if (barcodeUsed)
            {
                ModelState.AddModelError(nameof(book.Barcode), "Barcode already in use.");
                return ValidationProblem(ModelState);
            }

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBook), new { id = book.BookId }, book);
        }

        /// <summary>
        /// Updates an existing book.
        /// </summary>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateBook(int id, [FromBody] Book book)
        {
            if (id != book.BookId)
                return BadRequest("Id in URL does not match BookId in payload.");

            var exists = await _context.Books.AnyAsync(b => b.BookId == id);
            if (!exists) return NotFound();

            var barcodeUsed = await _context.Books.AnyAsync(b => b.Barcode == book.Barcode && b.BookId != id);
            if (barcodeUsed)
            {
                ModelState.AddModelError(nameof(book.Barcode), "Barcode already in use.");
                return ValidationProblem(ModelState);
            }

            _context.Entry(book).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Deletes a book by id (only if not on loan).
        /// </summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var onLoan = await _context.Loans.AnyAsync(l => l.BookId == id && l.ReturnedAtUtc == null);
            if (onLoan)
                return BadRequest("Cannot delete a copy that is currently on loan.");

            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
