using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CustomersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Customers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetCustomers()
        {
            var customers = await _context.Customers
                .AsNoTracking()
                .Select(c => new
                {
                    c.CustomerId,
                    c.Name,
                    c.CardNumber,
                    ActiveLoans = c.Loans.Count(l => l.ReturnedAtUtc == null)
                })
                .OrderBy(c => c.Name)
                .ToListAsync();

            return Ok(customers);
        }

        // GET: api/Customers/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<object>> GetCustomer(int id)
        {
            var c = await _context.Customers
                .Include(x => x.Loans).ThenInclude(l => l.Book)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.CustomerId == id);

            if (c == null) return NotFound();

            var result = new
            {
                c.CustomerId,
                c.Name,
                c.CardNumber,
                c.Email,
                c.Phone,
                RecentLoans = c.Loans
                    .OrderByDescending(l => l.LoanedAtUtc)
                    .Take(10)
                    .Select(l => new
                    {
                        l.LoanId,
                        BookTitle = l.Book.Title,
                        l.Book.Barcode,
                        l.LoanedAtUtc,
                        l.DueAtUtc,
                        l.ReturnedAtUtc
                    })
                    .ToList()
            };

            return Ok(result);
        }

        // POST: api/Customers
        [HttpPost]
        public async Task<ActionResult<Customer>> CreateCustomer([FromBody] Customer customer)
        {
            if (string.IsNullOrWhiteSpace(customer.Name))
                return BadRequest("Name is required.");

            customer.Name = customer.Name.Trim();
            customer.CardNumber = string.IsNullOrWhiteSpace(customer.CardNumber) ? null : customer.CardNumber.Trim();
            customer.Email = string.IsNullOrWhiteSpace(customer.Email) ? null : customer.Email.Trim();
            customer.Phone = string.IsNullOrWhiteSpace(customer.Phone) ? null : customer.Phone.Trim();

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCustomer), new { id = customer.CustomerId }, customer);
        }

        // PUT: api/Customers/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateCustomer(int id, [FromBody] Customer customer)
        {
            if (id != customer.CustomerId)
                return BadRequest("Id in URL does not match CustomerId in payload.");

            var existing = await _context.Customers.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Name = customer.Name?.Trim() ?? existing.Name;
            existing.CardNumber = string.IsNullOrWhiteSpace(customer.CardNumber) ? null : customer.CardNumber.Trim();
            existing.Email = string.IsNullOrWhiteSpace(customer.Email) ? null : customer.Email.Trim();
            existing.Phone = string.IsNullOrWhiteSpace(customer.Phone) ? null : customer.Phone.Trim();

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Customers/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var customer = await _context.Customers
                .Include(c => c.Loans)
                .FirstOrDefaultAsync(c => c.CustomerId == id);

            if (customer == null) return NotFound();

            // Optional: prevent delete if they still have active loans
            if (customer.Loans.Any(l => l.ReturnedAtUtc == null))
                return BadRequest("Cannot delete customer with active loans.");

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
