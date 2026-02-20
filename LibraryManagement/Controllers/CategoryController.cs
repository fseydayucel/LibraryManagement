using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Data;
using LibraryManagement.ViewModels.Categories;
using LibraryManagement.Models;

namespace LibraryManagement
{
    public class CategoryController : Controller
    {
        private readonly AppDbContext _context;
        public CategoryController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var vm = await _context.Categories.AsNoTracking()
                .Include(c => c.Books)
                .OrderBy(c => c.Name)
                .Select(c => new CategoryListItemViewModel
                {
                    CategoryId = c.CategoryId,
                    Name = c.Name,
                    BooksCount = c.Books.Count
                })
                .ToListAsync();
            return View(vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var c = await _context.Categories.AsNoTracking()
                .Include(x => x.Books)
                .FirstOrDefaultAsync(x => x.CategoryId == id);
            if (c == null) return NotFound();

            var vm = new CategoryDetailsViewModel
            {
                CategoryId = c.CategoryId,
                Name = c.Name,
                Books = c.Books.Select(b => (b.BookId, b.Title)).ToList()
            };
            return View(vm);
        }

        public IActionResult Create() => View(new CategoryFormViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryFormViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            _context.Categories.Add(new Category { Name = vm.Name.Trim() });
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var c = await _context.Categories.FindAsync(id);
            if (c == null) return NotFound();
            return View(new CategoryFormViewModel { CategoryId = c.CategoryId, Name = c.Name });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoryFormViewModel vm)
        {
            if (id != vm.CategoryId) return NotFound();
            if (!ModelState.IsValid) return View(vm);

            var c = await _context.Categories.FindAsync(id);
            if (c == null) return NotFound();

            c.Name = vm.Name.Trim();
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var c = await _context.Categories.AsNoTracking()
                .FirstOrDefaultAsync(x => x.CategoryId == id);
            if (c == null) return NotFound();

            return View(new CategoryDetailsViewModel { CategoryId = c.CategoryId, Name = c.Name });
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var c = await _context.Categories.FindAsync(id);
            if (c != null) _context.Categories.Remove(c);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
