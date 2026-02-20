using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryManagement.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }

        public string? CardNumber { get; set; }

        public string? Email { get; set; }

        public string? Phone { get; set; }

        public DateTime JoinedAtUtc { get; set; } = DateTime.UtcNow;

        public int MaxLoans { get; set; } = 10;

        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}