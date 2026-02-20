using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibraryBranchesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LibraryBranchesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/LibraryBranches
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetBranches()
        {
            var branches = await _context.LibraryBranches
                .AsNoTracking()
                .OrderBy(b => b.BranchName)
                .Select(b => new
                {
                    b.LibraryBranchId,
                    b.BranchName,
                    CopiesCount = b.Books.Count
                })
                .ToListAsync();

            return Ok(branches);
        }

        // GET: api/LibraryBranches/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<object>> GetBranch(int id)
        {
            var b = await _context.LibraryBranches
                .Include(x => x.Books)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.LibraryBranchId == id);

            if (b == null) return NotFound();

            var result = new
            {
                b.LibraryBranchId,
                b.BranchName,
                Books = b.Books
                    .Take(50)
                    .Select(c => new { c.BookId, c.Title, c.Barcode })
                    .ToList()
            };

            return Ok(result);
        }

        // POST: api/LibraryBranches
        [HttpPost]
        public async Task<ActionResult<LibraryBranch>> CreateBranch([FromBody] LibraryBranch branch)
        {
            if (string.IsNullOrWhiteSpace(branch.BranchName))
                return BadRequest("BranchName is required.");

            branch.BranchName = branch.BranchName.Trim();

            _context.LibraryBranches.Add(branch);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBranch), new { id = branch.LibraryBranchId }, branch);
        }

        // PUT: api/LibraryBranches/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateBranch(int id, [FromBody] LibraryBranch branch)
        {
            if (id != branch.LibraryBranchId)
                return BadRequest("Id in URL does not match LibraryBranchId in payload.");

            var existing = await _context.LibraryBranches.FindAsync(id);
            if (existing == null) return NotFound();

            existing.BranchName = branch.BranchName?.Trim() ?? existing.BranchName;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/LibraryBranches/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteBranch(int id)
        {
            var branch = await _context.LibraryBranches
                .Include(x => x.Books)
                .FirstOrDefaultAsync(x => x.LibraryBranchId == id);

            if (branch == null) return NotFound();

            // Same rule as MVC: cannot delete if it still has books 
            if (branch.Books.Any())
                return BadRequest("This branch still has books. Move or delete them first.");

            _context.LibraryBranches.Remove(branch);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
