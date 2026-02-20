using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using LibraryManagement.Models;
using Xunit;

namespace LibraryManagement.IntegrationTests
{
    public class LoansApiTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public LoansApiTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task CreateLoan_ThenReturn_Works()
        {
            var client = _factory.CreateClient();

            var customer = new Customer
            {
                Name = "Integration User",
                MaxLoans = 3
            };

            var customerResponse = await client.PostAsJsonAsync("/api/Customers", customer);
            Assert.Equal(HttpStatusCode.Created, customerResponse.StatusCode);

            var createdCustomer = await customerResponse.Content.ReadFromJsonAsync<Customer>();
            Assert.NotNull(createdCustomer);

            var booksResponse = await client.GetAsync("/api/Books");
            booksResponse.EnsureSuccessStatusCode();

            var books = await booksResponse.Content.ReadFromJsonAsync<Book[]>();
            Assert.NotNull(books);
            Assert.NotEmpty(books!);

            var book = books!.First(b => b.Status == CopyStatus.Available);

            var createLoanRequest = new LibraryManagement.Controllers.Api.LoansController.CreateLoanRequest(
                BookId: book.BookId,
                CustomerId: createdCustomer!.CustomerId,
                DueAtUtc: null
            );

            var loanCreateResponse = await client.PostAsJsonAsync("/api/Loans", createLoanRequest);
            Assert.Equal(HttpStatusCode.Created, loanCreateResponse.StatusCode);

            var loanCreated = await loanCreateResponse.Content.ReadFromJsonAsync<LoanCreatedDto>();
            Assert.NotNull(loanCreated);

            int loanId = loanCreated!.LoanId;

            var returnResponse = await client.PostAsync($"/api/Loans/{loanId}/return", null);
            Assert.Equal(HttpStatusCode.NoContent, returnResponse.StatusCode);
        }
    }
    class LoanCreatedDto
    {
        public int LoanId { get; set; }
        public int BookId { get; set; }
        public int CustomerId { get; set; }
    }
}
