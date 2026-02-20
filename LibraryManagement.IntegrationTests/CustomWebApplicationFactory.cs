using System.Linq;
using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagement.IntegrationTests
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureServices(services =>
            {
                var sp = services.BuildServiceProvider();

                using var scope = sp.CreateScope();
                var scopedServices = scope.ServiceProvider;
                var db = scopedServices.GetRequiredService<AppDbContext>();

                db.Database.EnsureDeleted();
                db.Database.EnsureCreated();

                if (!db.LibraryBranches.Any())
                {
                    db.LibraryBranches.Add(new LibraryBranch
                    {
                        BranchName = "Main Branch"
                    });
                    db.SaveChanges();
                }

                if (!db.Categories.Any())
                {
                    db.Categories.Add(new Category
                    {
                        Name = "General"
                    });
                    db.SaveChanges();
                }

                var branchId = db.LibraryBranches.First().LibraryBranchId;
                var categoryId = db.Categories.First().CategoryId;

                if (!db.Books.Any())
                {
                    db.Books.Add(new Book
                    {
                        Title = "Integration Test Book",
                        Barcode = "IT-001",
                        Status = CopyStatus.Available,
                        LibraryBranchId = branchId,
                        CategoryId = categoryId
                    });
                    db.SaveChanges();
                }
            });
        }
    }
}
