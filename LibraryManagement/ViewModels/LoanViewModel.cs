using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibraryManagement.ViewModels.Loans
{
    public class LoanFormViewModel
    {
        [Required, Display(Name = "Member")]
        public int? CustomerId { get; set; }

        [Required, Display(Name = "Book (Copy)")]
        public int? BookId { get; set; }

        [Required, Display(Name = "Due Date (UTC)")]
        public DateTime DueAtUtc { get; set; }

        public IEnumerable<SelectListItem> Customers { get; set; } = Enumerable.Empty<SelectListItem>();
        public IEnumerable<SelectListItem> AvailableBooks { get; set; } = Enumerable.Empty<SelectListItem>();
    }

    public class LoanListItemViewModel
    {
        public int LoanId { get; set; }
        public string Title { get; set; }
        public string Barcode { get; set; }
        public string CustomerName { get; set; }
        public DateTime LoanedAtUtc { get; set; }
        public DateTime DueAtUtc { get; set; }
        public bool IsReturned { get; set; }
    }

    public class LoanDetailsViewModel
    {
        public int LoanId { get; set; }

        public int BookId { get; set; }
        public string Title { get; set; }
        public string Barcode { get; set; }

        public int CustomerId { get; set; }
        public string CustomerName { get; set; }

        public DateTime LoanedAtUtc { get; set; }
        public DateTime DueAtUtc { get; set; }
        public DateTime? ReturnedAtUtc { get; set; }

        public bool IsOverdue => !ReturnedAtUtc.HasValue && DateTime.UtcNow > DueAtUtc;
    }
}
