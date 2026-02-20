using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LibraryManagement.Services
{
    public class DataSeeder
    {
        private readonly AppDbContext _db;
        private readonly ILogger<DataSeeder> _log;

        public DataSeeder(AppDbContext db, ILogger<DataSeeder> log)
        {
            _db = db;
            _log = log;
        }

        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            _log.LogInformation("Checking for existing seed data...");

            if (await _db.Books.AnyAsync(cancellationToken))
            {
                _log.LogInformation("Seed data already exists — skipping seeding.");
                return;
            }

            using var tx = await _db.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                // === Categories ===
                var categories = new[]
                {
                    new Category { Name = "Science Fiction" },
                    new Category { Name = "Fantasy" },
                    new Category { Name = "History" },
                    new Category { Name = "Biography" },
                    new Category { Name = "Mystery" }
                };
                _db.Categories.AddRange(categories);
                await _db.SaveChangesAsync(cancellationToken);

                // === Authors ===
                var authors = new[]
                {
                    new Author { Name = "Isaac Asimov" },
                    new Author { Name = "J.K. Rowling" },
                    new Author { Name = "George Orwell" },
                    new Author { Name = "J.R.R. Tolkien" },
                    new Author { Name = "Yuval Noah Harari" },
                    new Author { Name = "Agatha Christie" },
                    new Author { Name = "Stephen King" },
                    new Author { Name = "Walter Isaacson" }
                };
                _db.Authors.AddRange(authors);
                await _db.SaveChangesAsync(cancellationToken);

                // === Library Branches ===
                var branches = new[]
                {
                    new LibraryBranch { BranchName = "Downtown Library" },
                    new LibraryBranch { BranchName = "Uptown Library" },
                    new LibraryBranch { BranchName = "Riverside Library" },
                    new LibraryBranch { BranchName = "Hillview Library" }
                };
                _db.LibraryBranches.AddRange(branches);
                await _db.SaveChangesAsync(cancellationToken);

                // === Customers ===
                var customers = new[]
                {
                    new Customer { Name = "Alice Johnson", Email = "alice@example.com", Phone = "555-1234", CardNumber = "C1001" },
                    new Customer { Name = "Bob Smith", Email = "bob@example.com", Phone = "555-5678", CardNumber = "C1002" },
                    new Customer { Name = "Charlie Davis", Email = "charlie@example.com", Phone = "555-9012", CardNumber = "C1003" },
                    new Customer { Name = "Dana Lee", Email = "dana@example.com", Phone = "555-3456", CardNumber = "C1004" },
                    new Customer { Name = "Evan Brown", Email = "evan@example.com", Phone = "555-7890", CardNumber = "C1005" },
                    new Customer { Name = "Fiona Green", Email = "fiona@example.com", Phone = "555-4567", CardNumber = "C1006" },
                    new Customer { Name = "George White", Email = "george@example.com", Phone = "555-6543", CardNumber = "C1007" },
                    new Customer { Name = "Hannah Black", Email = "hannah@example.com", Phone = "555-7654", CardNumber = "C1008" },
                    new Customer { Name = "Ian Gray", Email = "ian@example.com", Phone = "555-8765", CardNumber = "C1009" },
                    new Customer { Name = "Julia Red", Email = "julia@example.com", Phone = "555-9876", CardNumber = "C1010" }
                };
                _db.Customers.AddRange(customers);
                await _db.SaveChangesAsync(cancellationToken);

                // === Books ===
                var sciFi = categories.First(c => c.Name == "Science Fiction");
                var fantasy = categories.First(c => c.Name == "Fantasy");
                var history = categories.First(c => c.Name == "History");
                var bio = categories.First(c => c.Name == "Biography");
                var mystery = categories.First(c => c.Name == "Mystery");

                var downtown = branches[0];
                var uptown = branches[1];
                var riverside = branches[2];
                var hillview = branches[3];

                var books = new List<Book>
                {
                    new Book { Title="Foundation", ISBN="9780553293357", Barcode="B001", LibraryBranch=downtown, Category=sciFi },
                    new Book { Title="I, Robot", ISBN="9780553382563", Barcode="B002", LibraryBranch=downtown, Category=sciFi },
                    new Book { Title="1984", ISBN="9780451524935", Barcode="B003", LibraryBranch=uptown, Category=sciFi },
                    new Book { Title="The Hobbit", ISBN="9780261103344", Barcode="B004", LibraryBranch=uptown, Category=fantasy },
                    new Book { Title="The Lord of the Rings", ISBN="9780261102385", Barcode="B005", LibraryBranch=uptown, Category=fantasy },
                    new Book { Title="Harry Potter and the Philosopher's Stone", ISBN="9780747532699", Barcode="B006", LibraryBranch=riverside, Category=fantasy },
                    new Book { Title="Harry Potter and the Chamber of Secrets", ISBN="9780747538493", Barcode="B007", LibraryBranch=riverside, Category=fantasy },
                    new Book { Title="Sapiens", ISBN="9780062316097", Barcode="B008", LibraryBranch=downtown, Category=history },
                    new Book { Title="Homo Deus", ISBN="9780062464316", Barcode="B009", LibraryBranch=downtown, Category=history },
                    new Book { Title="Murder on the Orient Express", ISBN="9780062073509", Barcode="B010", LibraryBranch=hillview, Category=mystery },
                    new Book { Title="Steve Jobs", ISBN="9781451648539", Barcode="B011", LibraryBranch=downtown, Category=bio },
                    new Book { Title="The Shining", ISBN="9780307743657", Barcode="B012", LibraryBranch=riverside, Category=mystery },
                    new Book { Title="Animal Farm", ISBN="9780451526342", Barcode="B013", LibraryBranch=uptown, Category=sciFi },
                    new Book { Title="The Silmarillion", ISBN="9780618391110", Barcode="B014", LibraryBranch=uptown, Category=fantasy },
                    new Book { Title="The Stand", ISBN="9780307743688", Barcode="B015", LibraryBranch=downtown, Category=mystery },
                    new Book { Title="Einstein: His Life and Universe", ISBN="9780743264747", Barcode="B016", LibraryBranch=downtown, Category=bio },
                    new Book { Title="The Man in the High Castle", ISBN="9780547572482", Barcode="B017", LibraryBranch=hillview, Category=sciFi }
                };

                // Add author relationships
                books[0].Authors.Add(authors[0]); // Asimov
                books[1].Authors.Add(authors[0]);
                books[2].Authors.Add(authors[2]); // Orwell
                books[3].Authors.Add(authors[3]); // Tolkien
                books[4].Authors.Add(authors[3]);
                books[5].Authors.Add(authors[1]); // Rowling
                books[6].Authors.Add(authors[1]);
                books[7].Authors.Add(authors[4]); // Harari
                books[8].Authors.Add(authors[4]);
                books[9].Authors.Add(authors[5]); // Christie
                books[10].Authors.Add(authors[7]); // Isaacson
                books[11].Authors.Add(authors[6]); // King
                books[12].Authors.Add(authors[2]); // Orwell
                books[13].Authors.Add(authors[3]); // Tolkien
                books[14].Authors.Add(authors[6]); // King
                books[15].Authors.Add(authors[7]); // Isaacson
                books[16].Authors.Add(authors[0]); // Asimov

                _db.Books.AddRange(books);
                await _db.SaveChangesAsync(cancellationToken);

                // === Loans ===
                var now = DateTime.UtcNow;
                var loans = new List<Loan>
                {
                    new Loan { Book = books[1], Customer = customers[0], LoanedAtUtc = now.AddDays(-14), DueAtUtc = now.AddDays(7), RenewalCount = 1 },
                    new Loan { Book = books[2], Customer = customers[1], LoanedAtUtc = now.AddDays(-10), DueAtUtc = now.AddDays(5), RenewalCount = 0 },
                    new Loan { Book = books[4], Customer = customers[2], LoanedAtUtc = now.AddDays(-7), DueAtUtc = now.AddDays(14), RenewalCount = 2 },
                    new Loan { Book = books[8], Customer = customers[3], LoanedAtUtc = now.AddDays(-4), DueAtUtc = now.AddDays(18), RenewalCount = 0 },
                    new Loan { Book = books[10], Customer = customers[4], LoanedAtUtc = now.AddDays(-3), DueAtUtc = now.AddDays(20), RenewalCount = 0 },
                    new Loan { Book = books[11], Customer = customers[5], LoanedAtUtc = now.AddDays(-2), DueAtUtc = now.AddDays(21), RenewalCount = 1 },
                    new Loan { Book = books[12], Customer = customers[6], LoanedAtUtc = now.AddDays(-8), DueAtUtc = now.AddDays(10), RenewalCount = 0 },
                    new Loan { Book = books[14], Customer = customers[7], LoanedAtUtc = now.AddDays(-5), DueAtUtc = now.AddDays(12), RenewalCount = 1 },
                    new Loan { Book = books[15], Customer = customers[8], LoanedAtUtc = now.AddDays(-9), DueAtUtc = now.AddDays(8), RenewalCount = 0 },
                    new Loan { Book = books[16], Customer = customers[9], LoanedAtUtc = now.AddDays(-6), DueAtUtc = now.AddDays(15), RenewalCount = 0 }
                };

                _db.Loans.AddRange(loans);

                // Update book statuses
                foreach (var loan in loans)
                    loan.Book.Status = CopyStatus.OnLoan;

                await _db.SaveChangesAsync(cancellationToken);
                await tx.CommitAsync(cancellationToken);

                _log.LogInformation("✅ Seeding completed successfully!");
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "❌ Seeding failed - rolling back.");
                await tx.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}
