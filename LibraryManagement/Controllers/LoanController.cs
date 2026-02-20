using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Data;
using LibraryManagement.ViewModels.Loans;
using LibraryManagement.Models;

namespace LibraryManagement
{
    public class LoanController : Controller
    {
        private readonly AppDbContext _context;
        public LoanController(AppDbContext context) => _context = context;

        private async Task<LoanFormViewModel> BuildVm(LoanFormViewModel? vm = null)
        {
            vm ??= new LoanFormViewModel { DueAtUtc = DateTime.UtcNow.AddDays(21) };

            vm.Customers = await _context.Customers.AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem
                {
                    Value = c.CustomerId.ToString(),
                    Text = c.Name
                })
                .ToListAsync();

            vm.AvailableBooks = await _context.Books.AsNoTracking()
                .Include(b => b.LibraryBranch)
                .Where(b => b.Status == CopyStatus.Available)
                .OrderBy(b => b.Title)
                .Select(b => new SelectListItem
                {
                    Value = b.BookId.ToString(),
                    Text = $"{b.Title} • {b.Barcode} • {b.LibraryBranch.BranchName}"
                })
                .ToListAsync();

            return vm;
        }

        public async Task<IActionResult> Index()
        {
            var vm = await _context.Loans.AsNoTracking()
                .Include(l => l.Book).ThenInclude(b => b.LibraryBranch)
                .Include(l => l.Customer)
                .OrderByDescending(l => l.LoanedAtUtc)
                .Take(200)
                .Select(l => new LoanListItemViewModel
                {
                    LoanId = l.LoanId,
                    Title = l.Book.Title,
                    Barcode = l.Book.Barcode,
                    CustomerName = l.Customer.Name,
                    LoanedAtUtc = l.LoanedAtUtc,
                    DueAtUtc = l.DueAtUtc,
                    IsReturned = l.ReturnedAtUtc != null
                })
                .ToListAsync();

            return View(vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var l = await _context.Loans.AsNoTracking()
                .Include(x => x.Book).ThenInclude(b => b.LibraryBranch)
                .Include(x => x.Customer)
                .FirstOrDefaultAsync(x => x.LoanId == id);
            if (l == null) return NotFound();

            return View(new LoanDetailsViewModel
            {
                LoanId = l.LoanId,
                BookId = l.BookId,
                Title = l.Book.Title,
                Barcode = l.Book.Barcode,
                CustomerId = l.CustomerId,
                CustomerName = l.Customer.Name,
                LoanedAtUtc = l.LoanedAtUtc,
                DueAtUtc = l.DueAtUtc,
                ReturnedAtUtc = l.ReturnedAtUtc
            });
        }

        public async Task<IActionResult> Create() => View(await BuildVm());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LoanFormViewModel vm)
        {
            if (!ModelState.IsValid) return View(await BuildVm(vm));

            var member = await _context.Customers.FindAsync(vm.CustomerId!.Value);
            var book = await _context.Books.FindAsync(vm.BookId!.Value);
            if (member == null || book == null) return NotFound();
            if (book.Status != CopyStatus.Available)
            {
                ModelState.AddModelError(nameof(vm.BookId), "This copy is not available.");
                return View(await BuildVm(vm));
            }

            var active = await _context.Loans.CountAsync(l => l.CustomerId == member.CustomerId && l.ReturnedAtUtc == null);
            if (active >= member.MaxLoans)
            {
                ModelState.AddModelError("", "Member reached maximum active loans.");
                return View(await BuildVm(vm));
            }

            var loan = new Loan
            {
                BookId = book.BookId,
                CustomerId = member.CustomerId,
                LoanedAtUtc = DateTime.UtcNow,
                DueAtUtc = vm.DueAtUtc.ToUniversalTime()
            };
            book.Status = CopyStatus.OnLoan;

            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Return(int id)
        {
            var l = await _context.Loans
                .Include(x => x.Book)
                .FirstOrDefaultAsync(x => x.LoanId == id);
            if (l == null) return NotFound();
            if (l.ReturnedAtUtc != null) return RedirectToAction(nameof(Details), new { id });

            l.ReturnedAtUtc = DateTime.UtcNow;
            l.Book.Status = CopyStatus.Available;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Renew(int id)
        {
            var l = await _context.Loans.FindAsync(id);
            if (l == null) return NotFound();
            if (l.ReturnedAtUtc != null) return BadRequest("Already returned.");

            if (DateTime.UtcNow > l.DueAtUtc) return BadRequest("Cannot renew overdue loans.");
            if (l.RenewalCount >= 2) return BadRequest("Renewal limit reached.");

            l.DueAtUtc = l.DueAtUtc.AddDays(14);
            l.RenewalCount += 1;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
