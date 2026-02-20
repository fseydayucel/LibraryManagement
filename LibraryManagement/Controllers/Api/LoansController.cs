using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoansController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LoansController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Loans
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetLoans()
        {
            var loans = await _context.Loans
                .Include(l => l.Book).ThenInclude(b => b.LibraryBranch)
                .Include(l => l.Customer)
                .AsNoTracking()
                .OrderByDescending(l => l.LoanedAtUtc)
                .Take(200)
                .Select(l => new
                {
                    l.LoanId,
                    BookId = l.BookId,
                    Title = l.Book.Title,
                    l.Book.Barcode,
                    BranchName = l.Book.LibraryBranch.BranchName,
                    CustomerId = l.CustomerId,
                    CustomerName = l.Customer.Name,
                    l.LoanedAtUtc,
                    l.DueAtUtc,
                    l.ReturnedAtUtc,
                    IsReturned = l.ReturnedAtUtc != null
                })
                .ToListAsync();

            return Ok(loans);
        }

        // GET: api/Loans/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<object>> GetLoan(int id)
        {
            var l = await _context.Loans
                .Include(x => x.Book).ThenInclude(b => b.LibraryBranch)
                .Include(x => x.Customer)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.LoanId == id);

            if (l == null) return NotFound();

            var result = new
            {
                l.LoanId,
                l.BookId,
                Title = l.Book.Title,
                l.Book.Barcode,
                l.CustomerId,
                CustomerName = l.Customer.Name,
                l.LoanedAtUtc,
                l.DueAtUtc,
                l.ReturnedAtUtc,
                l.RenewalCount
            };

            return Ok(result);
        }

        public record CreateLoanRequest(int BookId, int CustomerId, DateTime? DueAtUtc);

        // POST: api/Loans
        [HttpPost]
        public async Task<ActionResult<object>> CreateLoan([FromBody] CreateLoanRequest request)
        {
            var member = await _context.Customers.FindAsync(request.CustomerId);
            var book = await _context.Books.FindAsync(request.BookId);

            if (member == null || book == null)
                return NotFound("Member or book not found.");

            if (book.Status != CopyStatus.Available)
                return BadRequest("This copy is not available.");

            // Same business rule as MVC: max active loans per member 
            var active = await _context.Loans
                .CountAsync(l => l.CustomerId == member.CustomerId && l.ReturnedAtUtc == null);

            if (active >= member.MaxLoans)
                return BadRequest("Member reached maximum active loans.");

            var dueAt = request.DueAtUtc?.ToUniversalTime() ?? DateTime.UtcNow.AddDays(21);

            var loan = new Loan
            {
                BookId = book.BookId,
                CustomerId = member.CustomerId,
                LoanedAtUtc = DateTime.UtcNow,
                DueAtUtc = dueAt,
                RenewalCount = 0
            };

            book.Status = CopyStatus.OnLoan;

            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetLoan), new { id = loan.LoanId }, new
            {
                loan.LoanId,
                loan.BookId,
                loan.CustomerId,
                loan.LoanedAtUtc,
                loan.DueAtUtc
            });
        }

        // POST: api/Loans/5/return
        [HttpPost("{id:int}/return")]
        public async Task<IActionResult> ReturnLoan(int id)
        {
            var l = await _context.Loans
                .Include(x => x.Book)
                .FirstOrDefaultAsync(x => x.LoanId == id);

            if (l == null) return NotFound();

            if (l.ReturnedAtUtc != null)
                return BadRequest("Loan already returned.");

            l.ReturnedAtUtc = DateTime.UtcNow;
            l.Book.Status = CopyStatus.Available;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // POST: api/Loans/5/renew
        [HttpPost("{id:int}/renew")]
        public async Task<IActionResult> RenewLoan(int id)
        {
            var l = await _context.Loans.FindAsync(id);
            if (l == null) return NotFound();

            if (l.ReturnedAtUtc != null)
                return BadRequest("Already returned.");

            if (DateTime.UtcNow > l.DueAtUtc)
                return BadRequest("Cannot renew overdue loans.");

            if (l.RenewalCount >= 2)
                return BadRequest("Renewal limit reached.");

            l.DueAtUtc = l.DueAtUtc.AddDays(14);
            l.RenewalCount += 1;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Loans/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteLoan(int id)
        {
            var l = await _context.Loans.FindAsync(id);
            if (l == null) return NotFound();

            if (l.ReturnedAtUtc == null)
            {
                var book = await _context.Books.FindAsync(l.BookId);
                if (book != null)
                    book.Status = CopyStatus.Available;
            }

            _context.Loans.Remove(l);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
