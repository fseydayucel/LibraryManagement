using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.ViewModels.LibraryBranches
{
    public class LibraryBranchFormViewModel
    {
        public int? LibraryBranchId { get; set; }

        [Required, StringLength(200)]
        [Display(Name = "Branch Name")]
        public string BranchName { get; set; }
    }

    public class LibraryBranchListItemViewModel
    {
        public int LibraryBranchId { get; set; }
        public string BranchName { get; set; }
        public int CopiesCount { get; set; }
    }

    public class LibraryBranchDetailsViewModel
    {
        public int LibraryBranchId { get; set; }
        public string BranchName { get; set; }
        public List<(int BookId, string Title, string Barcode)> Books { get; set; } = new();
    }
}
