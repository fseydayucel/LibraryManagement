using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryManagement.Models
{
    public class LibraryBranch
    {
        public int LibraryBranchId { get; set; }
        public string BranchName { get; set; }
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}