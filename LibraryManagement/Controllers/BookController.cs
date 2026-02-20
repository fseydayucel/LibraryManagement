using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Data;
using LibraryManagement.Models;
using LibraryManagement.ViewModels.Books;

namespace LibraryManagement
{
    public class BookController : Controller
    {
        private readonly AppDbContext _context;
        public BookController(AppDbContext context) => _context = context;

        private async Task<BookFormViewModel> BuildFormVmAsync(BookFormViewModel? vm = null)
        {
            vm ??= new BookFormViewModel();
            vm.Categories = await _context.Categories.AsNoTracking()
                .OrderBy(c => c.Name).Select(c => new SelectListItem { Value = c.CategoryId.ToString(), Text = c.Name }).ToListAsync();
            vm.Authors = await _context.Authors.AsNoTracking()
                .OrderBy(a => a.Name).Select(a => new SelectListItem { Value = a.AuthorId.ToString(), Text = a.Name }).ToListAsync();
            vm.Branches = await _context.LibraryBranches.AsNoTracking()
                .OrderBy(b => b.BranchName).Select(b => new SelectListItem { Value = b.LibraryBranchId.ToString(), Text = b.BranchName }).ToListAsync();
            return vm;
        }

        public async Task<IActionResult> Index()
        {
            var vm = await _context.Books.AsNoTracking()
                .Include(b => b.Authors)
                .Include(b => b.Category)
                .Include(b => b.LibraryBranch)
                .OrderBy(b => b.Title)
                .Select(b => new BookListItemViewModel
                {
                    BookId = b.BookId,
                    Title = b.Title,
                    ISBN = b.ISBN,
                    AuthorsCsv = string.Join(", ", b.Authors.Select(a => a.Name)),
                    CategoryName = b.Category != null ? b.Category.Name : null,
                    Barcode = b.Barcode,
                    BranchName = b.LibraryBranch.BranchName,
                    ShelfLocation = b.ShelfLocation,
                    Status = b.Status
                })
                .ToListAsync();

            return View(vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var b = await _context.Books.AsNoTracking()
                .Include(x => x.Authors).Include(x => x.Category).Include(x => x.LibraryBranch)
                .FirstOrDefaultAsync(x => x.BookId == id);
            if (b == null) return NotFound();

            var vm = new BookDetailsViewModel
            {
                BookId = b.BookId,
                Title = b.Title,
                ISBN = b.ISBN,
                PublicationYear = b.PublicationYear,
                CategoryId = b.CategoryId,
                CategoryName = b.Category?.Name,
                Authors = b.Authors.Select(a => (a.AuthorId, a.Name)).ToList(),
                Barcode = b.Barcode,
                LibraryBranchId = b.LibraryBranchId,
                BranchName = b.LibraryBranch?.BranchName ?? "",
                ShelfLocation = b.ShelfLocation,
                Status = b.Status
            };
            return View(vm);
        }

        public async Task<IActionResult> Create() => View(await BuildFormVmAsync());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookFormViewModel vm)
        {
            if (!ModelState.IsValid) return View(await BuildFormVmAsync(vm));

            var exists = await _context.Books.AnyAsync(x => x.Barcode == vm.Barcode);
            if (exists) { ModelState.AddModelError(nameof(vm.Barcode), "Barcode already in use."); return View(await BuildFormVmAsync(vm)); }

            var book = new Book
            {
                Title = vm.Title.Trim(),
                ISBN = string.IsNullOrWhiteSpace(vm.ISBN) ? null : vm.ISBN.Trim(),
                PublicationYear = vm.PublicationYear,
                CategoryId = vm.CategoryId,
                Barcode = vm.Barcode.Trim(),
                LibraryBranchId = vm.LibraryBranchId!.Value,
                ShelfLocation = string.IsNullOrWhiteSpace(vm.ShelfLocation) ? null : vm.ShelfLocation.Trim(),
                Status = vm.Status
            };

            book.Authors = await _context.Authors
                .Where(a => vm.SelectedAuthorIds.Contains(a.AuthorId)).ToListAsync();

            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var b = await _context.Books
                .Include(x => x.Authors)
                .FirstOrDefaultAsync(x => x.BookId == id);
            if (b == null) return NotFound();

            var vm = new BookFormViewModel
            {
                BookId = b.BookId,
                Title = b.Title,
                ISBN = b.ISBN,
                PublicationYear = b.PublicationYear,
                CategoryId = b.CategoryId,
                SelectedAuthorIds = b.Authors.Select(a => a.AuthorId).ToList(),
                Barcode = b.Barcode,
                LibraryBranchId = b.LibraryBranchId,
                ShelfLocation = b.ShelfLocation,
                Status = b.Status
            };
            return View(await BuildFormVmAsync(vm));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BookFormViewModel vm)
        {
            if (id != vm.BookId) return NotFound();
            if (!ModelState.IsValid) return View(await BuildFormVmAsync(vm));

            var b = await _context.Books.Include(x => x.Authors).FirstOrDefaultAsync(x => x.BookId == id);
            if (b == null) return NotFound();

            var barcodeUsed = await _context.Books.AnyAsync(x => x.Barcode == vm.Barcode && x.BookId != id);
            if (barcodeUsed) { ModelState.AddModelError(nameof(vm.Barcode), "Barcode already in use."); return View(await BuildFormVmAsync(vm)); }

            b.Title = vm.Title.Trim();
            b.ISBN = string.IsNullOrWhiteSpace(vm.ISBN) ? null : vm.ISBN.Trim();
            b.PublicationYear = vm.PublicationYear;
            b.CategoryId = vm.CategoryId;
            b.Barcode = vm.Barcode.Trim();
            b.LibraryBranchId = vm.LibraryBranchId!.Value;
            b.ShelfLocation = string.IsNullOrWhiteSpace(vm.ShelfLocation) ? null : vm.ShelfLocation.Trim();
            b.Status = vm.Status;

            var selected = vm.SelectedAuthorIds.ToHashSet();
            b.Authors = await _context.Authors.Where(a => selected.Contains(a.AuthorId)).ToListAsync();

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var b = await _context.Books.AsNoTracking()
                .Include(x => x.LibraryBranch).FirstOrDefaultAsync(x => x.BookId == id);
            if (b == null) return NotFound();
            return View(new BookDetailsViewModel
            {
                BookId = b.BookId,
                Title = b.Title,
                ISBN = b.ISBN,
                Barcode = b.Barcode,
                BranchName = b.LibraryBranch?.BranchName ?? "",
                Status = b.Status
            });
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var onLoan = await _context.Loans.AnyAsync(l => l.BookId == id && l.ReturnedAtUtc == null);
            if (onLoan) { ModelState.AddModelError("", "Cannot delete a copy that is currently on loan."); return await Delete(id); }

            var b = await _context.Books.FindAsync(id);
            if (b != null) _context.Books.Remove(b);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
