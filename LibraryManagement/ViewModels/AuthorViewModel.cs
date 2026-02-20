using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.ViewModels.Authors
{
    public class AuthorFormViewModel
    {
        public int? AuthorId { get; set; }

        [Required, StringLength(200)]
        public string Name { get; set; }
    }

    public class AuthorListItemViewModel
    {
        public int AuthorId { get; set; }
        public string Name { get; set; }
        public int BooksCount { get; set; }
    }

    public class AuthorDetailsViewModel
    {
        public int AuthorId { get; set; }
        public string Name { get; set; }

        public List<(int BookId, string Title, string Barcode)> Books { get; set; } = new();
    }
}