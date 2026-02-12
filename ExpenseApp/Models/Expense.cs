using System.ComponentModel.DataAnnotations;

namespace ExpenseApp.Models
{
    public enum ExpenseCategory
    {
        [Display(Name = "Utility Bills")]
        UtilityBills,
        
        [Display(Name = "Philosophy")]
        Philosophy,
        
        [Display(Name = "Medicine")]
        Medicine
    }

    public class Expense
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a category")]
        [Display(Name = "Category")]
        public ExpenseCategory Category { get; set; }

        [Required(ErrorMessage = "Please enter the expense amount")]
        [Display(Name = "Amount")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        [DataType(DataType.Currency)]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Please enter a description")]
        [Display(Name = "Description")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a date")]
        [Display(Name = "Date")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
