using System;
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
    public class LoansControllerTests
    {
        private AppDbContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // new DB per test
                .Options;

            var context = new AppDbContext(options);

            return context;
        }

        private async Task SeedCustomerWithMaxLoansAsync(AppDbContext context, int maxLoans)
        {
            var customer = new Customer
            {
                CustomerId = 1,
                Name = "Test User",
                MaxLoans = maxLoans
            };

            context.Customers.Add(customer);

            for (int i = 0; i < maxLoans; i++)
            {
                var book = new Book
                {
                    BookId = i + 1,
                    Title = $"Book {i + 1}",
                    Barcode = $"BC-{i + 1}",
                    Status = CopyStatus.OnLoan
                };

                context.Books.Add(book);

                context.Loans.Add(new Loan
                {
                    LoanId = i + 1,
                    BookId = book.BookId,
                    CustomerId = customer.CustomerId,
                    LoanedAtUtc = DateTime.UtcNow.AddDays(-1),
                    DueAtUtc = DateTime.UtcNow.AddDays(7),
                    ReturnedAtUtc = null
                });
            }

            await context.SaveChangesAsync();
        }

        [Fact]
        public async Task CreateLoan_Fails_WhenBookNotAvailable()
        {
            // Arrange
            var context = CreateInMemoryContext();

            var customer = new Customer
            {
                CustomerId = 1,
                Name = "Bob",
                MaxLoans = 5
            };
            var book = new Book
            {
                BookId = 1,
                Title = "On Loan",
                Barcode = "BC-1",
                Status = CopyStatus.OnLoan
            };

            context.Customers.Add(customer);
            context.Books.Add(book);
            await context.SaveChangesAsync();

            var controller = new LoansController(context);
            var request = new LoansController.CreateLoanRequest(
                BookId: 1,
                CustomerId: 1,
                DueAtUtc: null
            );

            // Act
            var result = await controller.CreateLoan(request);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal("This copy is not available.", badRequest.Value);
        }

        [Fact]
        public async Task CreateLoan_Fails_WhenCustomerReachedMaxLoans()
        {
            // Arrange
            var context = CreateInMemoryContext();
            await SeedCustomerWithMaxLoansAsync(context, maxLoans: 3);

            // Add another available book
            var newBook = new Book
            {
                BookId = 999,
                Title = "Another Book",
                Barcode = "BC-999",
                Status = CopyStatus.Available
            };
            context.Books.Add(newBook);
            await context.SaveChangesAsync();

            var controller = new LoansController(context);
            var request = new LoansController.CreateLoanRequest(
                BookId: 999,
                CustomerId: 1,
                DueAtUtc: null
            );

            // Act
            var result = await controller.CreateLoan(request);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal("Member reached maximum active loans.", badRequest.Value);
        }

        [Fact]
        public async Task RenewLoan_Fails_WhenOverdue()
        {
            // Arrange
            var context = CreateInMemoryContext();

            var loan = new Loan
            {
                LoanId = 1,
                BookId = 1,
                CustomerId = 1,
                LoanedAtUtc = DateTime.UtcNow.AddDays(-30),
                DueAtUtc = DateTime.UtcNow.AddDays(-1),  // already overdue
                ReturnedAtUtc = null,
                RenewalCount = 0
            };

            context.Loans.Add(loan);
            await context.SaveChangesAsync();

            var controller = new LoansController(context);

            // Act
            var result = await controller.RenewLoan(1);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Cannot renew overdue loans.", badRequest.Value);
        }

        [Fact]
        public async Task RenewLoan_Fails_WhenRenewalLimitReached()
        {
            // Arrange
            var context = CreateInMemoryContext();

            var loan = new Loan
            {
                LoanId = 1,
                BookId = 1,
                CustomerId = 1,
                LoanedAtUtc = DateTime.UtcNow.AddDays(-5),
                DueAtUtc = DateTime.UtcNow.AddDays(5), // not overdue
                ReturnedAtUtc = null,
                RenewalCount = 2   // already at limit
            };

            context.Loans.Add(loan);
            await context.SaveChangesAsync();

            var controller = new LoansController(context);

            // Act
            var result = await controller.RenewLoan(1);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Renewal limit reached.", badRequest.Value);
        }
    }
}
