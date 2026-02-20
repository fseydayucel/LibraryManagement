namespace LibraryManagement.Models
{
    public class Loan
    {
        public int LoanId { get; set; }

        public int BookId { get; set; } 
        public Book Book { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public DateTime LoanedAtUtc { get; set; }
        public DateTime DueAtUtc { get; set; }
        public DateTime? ReturnedAtUtc { get; set; }
        public int RenewalCount { get; set; } = 0;
    }
}
