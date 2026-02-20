using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryManagement.Models
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string? ISBN { get; set; }

        public int? PublicationYear { get; set; }

        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

        public ICollection<Author> Authors { get; set; } = new List<Author>();
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();

        public string Barcode { get; set; }      

        public int LibraryBranchId { get; set; }
        public LibraryBranch? LibraryBranch { get; set; }

        public string? ShelfLocation { get; set; }

        public CopyStatus Status { get; set; } = CopyStatus.Available;

        public bool IsAvailable => Status == CopyStatus.Available;
    }
}