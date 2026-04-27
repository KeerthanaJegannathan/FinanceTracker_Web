using System.ComponentModel.DataAnnotations;

namespace FinanceTracker_Web.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Category Name")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Type")]
        public CategoryType Type { get; set; } = CategoryType.Both;

        [Display(Name = "Colour")]
        public string Colour { get; set; } = "#95A5A6";

        public bool IsDefault { get; set; } = true;

        // Navigation property — gives EF Core the one-to-many relationship
        //public ICollection<Transaction> Transactions { get; set; }
        //    = new List<Transaction>();
    }

    public enum CategoryType
    {
        Income = 0,
        Expense = 1,
        Both = 2
    }

}
