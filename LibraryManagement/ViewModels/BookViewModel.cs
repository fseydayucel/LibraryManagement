using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;

namespace LibraryManagement.ViewModels.Books
{
    public class BookFormViewModel
    {
        public int? BookId { get; set; }

        [Required, StringLength(300)]
        public string Title { get; set; }

        [StringLength(20)]
        public string? ISBN { get; set; }

        public int? PublicationYear { get; set; }

        [Display(Name = "Category")]
        public int? CategoryId { get; set; }

        [Display(Name = "Authors"), Required(ErrorMessage = "Select at least one author.")]
        public List<int> SelectedAuthorIds { get; set; } = new();

        [Required, StringLength(50)]
        public string Barcode { get; set; }

        [Required, Display(Name = "Branch")]
        public int? LibraryBranchId { get; set; }

        [StringLength(50)]
        public string? ShelfLocation { get; set; }

        public CopyStatus Status { get; set; } = CopyStatus.Available;

        public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();
        public IEnumerable<SelectListItem> Authors { get; set; } = Enumerable.Empty<SelectListItem>();
        public IEnumerable<SelectListItem> Branches { get; set; } = Enumerable.Empty<SelectListItem>();
    }

    public class BookListItemViewModel
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string? ISBN { get; set; }
        public string AuthorsCsv { get; set; }
        public string? CategoryName { get; set; }
        public string Barcode { get; set; }
        public string BranchName { get; set; }
        public string? ShelfLocation { get; set; }
        public CopyStatus Status { get; set; }
    }

    public class BookDetailsViewModel
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string? ISBN { get; set; }
        public int? PublicationYear { get; set; }
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public List<(int AuthorId, string AuthorName)> Authors { get; set; } = new();
        public string Barcode { get; set; }
        public int LibraryBranchId { get; set; }
        public string BranchName { get; set; }
        public string? ShelfLocation { get; set; }
        public CopyStatus Status { get; set; }
        public bool IsAvailable => Status == CopyStatus.Available;
    }
}