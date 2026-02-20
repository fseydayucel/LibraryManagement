using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Data;
using LibraryManagement.ViewModels.Customers;
using LibraryManagement.Models;

namespace LibraryManagement
{
    public class CustomerController : Controller
    {
        private readonly AppDbContext _context;
        public CustomerController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var vm = await _context.Customers.AsNoTracking()
                .Select(c => new CustomerListItemViewModel
                {
                    CustomerId = c.CustomerId,
                    Name = c.Name,
                    CardNumber = c.CardNumber,
                    ActiveLoans = c.Loans.Count(l => l.ReturnedAtUtc == null)
                })
                .OrderBy(c => c.Name).ToListAsync();

            return View(vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var c = await _context.Customers.AsNoTracking()
                .Include(x => x.Loans).ThenInclude(l => l.Book)
                .FirstOrDefaultAsync(x => x.CustomerId == id);
            if (c == null) return NotFound();

            var vm = new CustomerDetailsViewModel
            {
                CustomerId = c.CustomerId,
                Name = c.Name,
                CardNumber = c.CardNumber,
                Email = c.Email,
                Phone = c.Phone,
                RecentLoans = c.Loans.OrderByDescending(l => l.LoanedAtUtc).Take(10)
                    .Select(l => (l.LoanId, l.Book.Title, l.Book.Barcode, l.LoanedAtUtc, l.DueAtUtc, l.ReturnedAtUtc))
                    .ToList()
            };
            return View(vm);
        }

        public IActionResult Create() => View(new CustomerFormViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerFormViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            _context.Customers.Add(new Customer
            {
                Name = vm.Name.Trim(),
                CardNumber = string.IsNullOrWhiteSpace(vm.CardNumber) ? null : vm.CardNumber.Trim(),
                Email = string.IsNullOrWhiteSpace(vm.Email) ? null : vm.Email.Trim(),
                Phone = string.IsNullOrWhiteSpace(vm.Phone) ? null : vm.Phone.Trim()
            });
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var c = await _context.Customers.FindAsync(id);
            if (c == null) return NotFound();
            return View(new CustomerFormViewModel
            {
                CustomerId = c.CustomerId,
                Name = c.Name,
                CardNumber = c.CardNumber,
                Email = c.Email,
                Phone = c.Phone
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CustomerFormViewModel vm)
        {
            if (id != vm.CustomerId) return NotFound();
            if (!ModelState.IsValid) return View(vm);
            var c = await _context.Customers.FindAsync(id);
            if (c == null) return NotFound();
            c.Name = vm.Name.Trim();
            c.CardNumber = string.IsNullOrWhiteSpace(vm.CardNumber) ? null : vm.CardNumber.Trim();
            c.Email = string.IsNullOrWhiteSpace(vm.Email) ? null : vm.Email.Trim();
            c.Phone = string.IsNullOrWhiteSpace(vm.Phone) ? null : vm.Phone.Trim();
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var c = await _context.Customers.AsNoTracking().FirstOrDefaultAsync(x => x.CustomerId == id);
            if (c == null) return NotFound();
            return View(new CustomerDetailsViewModel { CustomerId = c.CustomerId, Name = c.Name, CardNumber = c.CardNumber, Email = c.Email, Phone = c.Phone });
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var c = await _context.Customers.FindAsync(id);
            if (c != null) _context.Customers.Remove(c);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
