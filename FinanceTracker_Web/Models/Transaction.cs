using System.ComponentModel.DataAnnotations;

namespace FinanceTracker_Web.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        [Display(Name = "Amount (£)")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Please select a category")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        //// Navigation property — EF Core populates this automatically via JOIN
        //// [Required] is NOT added here — EF handles the FK relationship
        //public Category? Category { get; set; }

        [Required(ErrorMessage = "Please select a date")]
        [DataType(DataType.Date)]
        [Display(Name = "Date")]
        public DateTime Date { get; set; } = DateTime.Today;

        [MaxLength(200)]
        [Display(Name = "Note (optional)")]
        public string Note { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Type")]
        public TransactionType Type { get; set; } = TransactionType.Expense;
    }

    public enum TransactionType
    {
        Income = 0,
        Expense = 1
    }

}
