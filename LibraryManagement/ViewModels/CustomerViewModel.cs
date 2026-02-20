using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.ViewModels.Customers
{
    public class CustomerFormViewModel
    {
        public int? CustomerId { get; set; }

        [Required, StringLength(200)]
        public string Name { get; set; }

        [StringLength(50)]
        public string? CardNumber { get; set; }

        [StringLength(200)]
        public string? Email { get; set; }

        [StringLength(50)]
        public string? Phone { get; set; }
    }

    public class CustomerListItemViewModel
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string? CardNumber { get; set; }
        public int ActiveLoans { get; set; }
    }

    public class CustomerDetailsViewModel
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string? CardNumber { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }

        public List<(int LoanId, string Title, string Barcode, DateTime LoanedAtUtc, DateTime DueAtUtc, DateTime? ReturnedAtUtc)> RecentLoans { get; set; } = new();
    }
}
