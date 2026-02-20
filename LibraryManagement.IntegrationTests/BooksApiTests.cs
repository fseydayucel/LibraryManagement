using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using LibraryManagement.Models;
using Xunit;

namespace LibraryManagement.IntegrationTests
{
    public class BooksApiTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public BooksApiTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetBooks_ReturnsOk_AndJson()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await client.GetAsync("/api/Books");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var books = await response.Content.ReadFromJsonAsync<Book[]>();
            Assert.NotNull(books);
            Assert.NotEmpty(books!);
        }

        [Fact]
        public async Task CreateBook_ThenGetById_Works()
        {
            // Arrange
            var client = _factory.CreateClient();

            var newBook = new Book
            {
                Title = "New Integration Book",
                Barcode = "IT-NEW-1",
                Status = CopyStatus.Available,
                LibraryBranchId = 1,
                CategoryId = 1
            };

            // Act: create
            var createResponse = await client.PostAsJsonAsync("/api/Books", newBook);
            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

            var created = await createResponse.Content.ReadFromJsonAsync<Book>();
            Assert.NotNull(created);
            Assert.True(created!.BookId > 0);

            // Act: get by id
            var getResponse = await client.GetAsync($"/api/Books/{created.BookId}");
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

            var fetched = await getResponse.Content.ReadFromJsonAsync<Book>();
            Assert.NotNull(fetched);
            Assert.Equal("New Integration Book", fetched!.Title);
            Assert.Equal("IT-NEW-1", fetched.Barcode);
        }

    }
}
