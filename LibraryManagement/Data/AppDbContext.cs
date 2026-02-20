using LibraryManagement.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Data
{
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // === DbSets ===
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<LibraryBranch> LibraryBranches { get; set; }
        public DbSet<Loan> Loans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // === Author ===
            modelBuilder.Entity<Author>(entity =>
            {
                entity.HasKey(a => a.AuthorId);
                entity.Property(a => a.Name)
                      .IsRequired()
                      .HasMaxLength(200);
            });

            // === Book ===
            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(b => b.BookId);

                entity.Property(b => b.Title)
                      .IsRequired()
                      .HasMaxLength(300);

                entity.Property(b => b.Barcode)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.Property(b => b.ISBN)
                      .HasMaxLength(20);

                entity.Property(b => b.ShelfLocation)
                      .HasMaxLength(50);

                // Category (many-to-one)
                entity.HasOne(b => b.Category)
                      .WithMany(c => c.Books)
                      .HasForeignKey(b => b.CategoryId)
                      .OnDelete(DeleteBehavior.SetNull);

                // LibraryBranch (many-to-one)
                entity.HasOne(b => b.LibraryBranch)
                      .WithMany(lb => lb.Books)
                      .HasForeignKey(b => b.LibraryBranchId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Book - Author (many-to-many)
                entity.HasMany(b => b.Authors)
                      .WithMany(a => a.Books)
                      .UsingEntity<Dictionary<string, object>>(
                          "BookAuthor",
                          j => j.HasOne<Author>()
                                .WithMany()
                                .HasForeignKey("AuthorId")
                                .OnDelete(DeleteBehavior.Cascade),
                          j => j.HasOne<Book>()
                                .WithMany()
                                .HasForeignKey("BookId")
                                .OnDelete(DeleteBehavior.Cascade),
                          j =>
                          {
                              j.HasKey("BookId", "AuthorId");
                              j.ToTable("BookAuthors");
                          });
            });

            // === Category ===
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(c => c.CategoryId);
                entity.Property(c => c.Name)
                      .IsRequired()
                      .HasMaxLength(150);
            });

            // === LibraryBranch ===
            modelBuilder.Entity<LibraryBranch>(entity =>
            {
                entity.HasKey(lb => lb.LibraryBranchId);
                entity.Property(lb => lb.BranchName)
                      .IsRequired()
                      .HasMaxLength(200);
            });

            // === Customer ===
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(cu => cu.CustomerId);
                entity.Property(cu => cu.Name)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(cu => cu.CardNumber)
                      .HasMaxLength(50);

                entity.Property(cu => cu.Email)
                      .HasMaxLength(200);

                entity.Property(cu => cu.Phone)
                      .HasMaxLength(50);
            });

            // === Loan ===
            modelBuilder.Entity<Loan>(entity =>
            {
                entity.HasKey(l => l.LoanId);

                entity.HasOne(l => l.Book)
                      .WithMany(b => b.Loans)
                      .HasForeignKey(l => l.BookId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(l => l.Customer)
                      .WithMany(c => c.Loans)
                      .HasForeignKey(l => l.CustomerId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.Property(l => l.LoanedAtUtc)
                      .IsRequired();

                entity.Property(l => l.DueAtUtc)
                      .IsRequired();
            });
        }
    }
}
