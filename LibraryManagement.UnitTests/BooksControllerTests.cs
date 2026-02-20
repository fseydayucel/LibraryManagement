using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryManagement.Controllers.Api;
using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace LibraryManagement.UnitTests
{
    public class BooksControllerTests
    {
        private AppDbContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // new DB per test
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task CreateBook_Succeeds_With_Unique_Barcode()
        {
            // Arrange
            var context = CreateInMemoryContext();

            var controller = new BooksController(context);

            var newBook = new Book
            {
                Title = "Domain-Driven Design",
                Barcode = "DDD-001",
                Status = CopyStatus.Available
            };

            // Act
            var result = await controller.CreateBook(newBook);

            // Assert
            var actionResult = Assert.IsType<ActionResult<Book>>(result);
            var created = Assert.IsType<CreatedAtActionResult>(actionResult.Result);

            var createdBook = Assert.IsType<Book>(created.Value);
            Assert.Equal("Domain-Driven Design", createdBook.Title);
            Assert.Equal("DDD-001", createdBook.Barcode);

            Assert.Equal(1, context.Books.Count());
            Assert.Equal("DDD-001", context.Books.Single().Barcode);
        }

        [Fact]
        public async Task DeleteBook_Fails_When_Book_Is_On_Active_Loan()
        {
            // Arrange
            var context = CreateInMemoryContext();

            var book = new Book
            {
                BookId = 1,
                Title = "On Loan Book",
                Barcode = "BC-LOAN",
                Status = CopyStatus.OnLoan
            };

            var customer = new Customer
            {
                CustomerId = 1,
                Name = "Test Customer",
                MaxLoans = 3
            };

            context.Books.Add(book);
            context.Customers.Add(customer);

            context.Loans.Add(new Loan
            {
                LoanId = 1,
                BookId = book.BookId,
                CustomerId = customer.CustomerId,
                LoanedAtUtc = DateTime.UtcNow.AddDays(-1),
                DueAtUtc = DateTime.UtcNow.AddDays(7),
                ReturnedAtUtc = null // active loan
            });

            await context.SaveChangesAsync();

            var controller = new BooksController(context);

            // Act
            var result = await controller.DeleteBook(book.BookId);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Cannot delete a copy that is currently on loan.", badRequest.Value);

            // Ensure book is still in DB
            Assert.Equal(1, context.Books.Count());
        }

        [Fact]
        public async Task DeleteBook_Succeeds_When_Not_On_Loan()
        {
            // Arrange
            var context = CreateInMemoryContext();

            var book = new Book
            {
                BookId = 1,
                Title = "Removable Book",
                Barcode = "BC-DEL",
                Status = CopyStatus.Available
            };

            context.Books.Add(book);
            await context.SaveChangesAsync();

            var controller = new BooksController(context);

            // Act
            var result = await controller.DeleteBook(book.BookId);

            // Assert
            var noContent = Assert.IsType<NoContentResult>(result);
            Assert.Equal(0, context.Books.Count());
        }

        [Fact]
        public async Task UpdateBook_Fails_When_Ids_Do_Not_Match()
        {
            // Arrange
            var context = CreateInMemoryContext();

            var existing = new Book
            {
                BookId = 1,
                Title = "Original Title",
                Barcode = "BC-ORIG",
                Status = CopyStatus.Available
            };

            context.Books.Add(existing);
            await context.SaveChangesAsync();

            var controller = new BooksController(context);

            var updated = new Book
            {
                BookId = 2, // mismatched id
                Title = "Updated Title",
                Barcode = "BC-ORIG",
                Status = CopyStatus.Available
            };

            // Act
            var result = await controller.UpdateBook(1, updated);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Id in URL does not match BookId in payload.", badRequest.Value);

            // Ensure original book not changed
            var bookInDb = context.Books.Single();
            Assert.Equal("Original Title", bookInDb.Title);
        }
    }
}
