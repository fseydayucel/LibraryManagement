using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Data;
using LibraryManagement.ViewModels.LibraryBranches;

namespace LibraryManagement
{
    public class LibraryBranchController : Controller
    {
        private readonly AppDbContext _context;
        public LibraryBranchController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var vm = await _context.LibraryBranches.AsNoTracking()
                .OrderBy(b => b.BranchName)
                .Select(b => new LibraryBranchListItemViewModel
                {
                    LibraryBranchId = b.LibraryBranchId,
                    BranchName = b.BranchName,
                    CopiesCount = b.Books.Count
                }).ToListAsync();
            return View(vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var b = await _context.LibraryBranches.AsNoTracking()
                .Include(x => x.Books)
                .FirstOrDefaultAsync(x => x.LibraryBranchId == id);
            if (b == null) return NotFound();

            return View(new LibraryBranchDetailsViewModel
            {
                LibraryBranchId = b.LibraryBranchId,
                BranchName = b.BranchName,
                Books = b.Books.Take(20).Select(c => (c.BookId, c.Title, c.Barcode)).ToList()
            });
        }

        public IActionResult Create() => View(new LibraryBranchFormViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LibraryBranchFormViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            _context.LibraryBranches.Add(new Models.LibraryBranch { BranchName = vm.BranchName.Trim() });
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var b = await _context.LibraryBranches.FindAsync(id);
            if (b == null) return NotFound();
            return View(new LibraryBranchFormViewModel { LibraryBranchId = b.LibraryBranchId, BranchName = b.BranchName });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, LibraryBranchFormViewModel vm)
        {
            if (id != vm.LibraryBranchId) return NotFound();
            if (!ModelState.IsValid) return View(vm);
            var b = await _context.LibraryBranches.FindAsync(id);
            if (b == null) return NotFound();
            b.BranchName = vm.BranchName.Trim();
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var b = await _context.LibraryBranches.AsNoTracking().FirstOrDefaultAsync(x => x.LibraryBranchId == id);
            if (b == null) return NotFound();
            return View(new LibraryBranchDetailsViewModel { LibraryBranchId = b.LibraryBranchId, BranchName = b.BranchName });
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var branch = await _context.LibraryBranches.Include(x => x.Books).FirstOrDefaultAsync(x => x.LibraryBranchId == id);
            if (branch == null) return NotFound();
            if (branch.Books.Any())
            {
                ModelState.AddModelError("", "This branch still has books. Move or delete them first.");
                return View("Delete", new LibraryBranchDetailsViewModel { LibraryBranchId = branch.LibraryBranchId, BranchName = branch.BranchName });
            }
            _context.LibraryBranches.Remove(branch);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
