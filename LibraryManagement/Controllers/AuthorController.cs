using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Data;
using LibraryManagement.ViewModels.Authors;
using LibraryManagement.Models;

namespace LibraryManagement
{
    public class AuthorController : Controller
    {
        private readonly AppDbContext _context;
        public AuthorController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var vm = await _context.Authors.AsNoTracking()
                .OrderBy(a => a.Name)
                .Select(a => new AuthorListItemViewModel
                {
                    AuthorId = a.AuthorId,
                    Name = a.Name,
                    BooksCount = a.Books.Count
                })
                .ToListAsync();

            return View(vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var a = await _context.Authors.AsNoTracking()
                .Include(x => x.Books)
                .FirstOrDefaultAsync(x => x.AuthorId == id);
            if (a == null) return NotFound();

            var vm = new AuthorDetailsViewModel
            {
                AuthorId = a.AuthorId,
                Name = a.Name,
                Books = a.Books.Select(b => (b.BookId, b.Title, b.Barcode)).ToList()
            };
            return View(vm);
        }

        public IActionResult Create() => View(new AuthorFormViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AuthorFormViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            _context.Authors.Add(new Author { Name = vm.Name.Trim() });
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var a = await _context.Authors.FindAsync(id);
            if (a == null) return NotFound();
            return View(new AuthorFormViewModel { AuthorId = a.AuthorId, Name = a.Name });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AuthorFormViewModel vm)
        {
            if (id != vm.AuthorId) return NotFound();
            if (!ModelState.IsValid) return View(vm);

            var a = await _context.Authors.FindAsync(id);
            if (a == null) return NotFound();
            a.Name = vm.Name.Trim();
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var a = await _context.Authors.AsNoTracking()
                .FirstOrDefaultAsync(x => x.AuthorId == id);
            if (a == null) return NotFound();
            return View(new AuthorDetailsViewModel { AuthorId = a.AuthorId, Name = a.Name });
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var a = await _context.Authors.FindAsync(id);
            if (a != null) _context.Authors.Remove(a);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
