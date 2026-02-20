using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibraryManagement.ViewModels.Categories
{
    public class CategoryFormViewModel
    {
        public int? CategoryId { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; }
    }

    public class CategoryListItemViewModel
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public int BooksCount { get; set; }
    }

    public class CategoryDetailsViewModel
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public List<(int BookId, string Title)> Books { get; set; } = new();
    }
}
