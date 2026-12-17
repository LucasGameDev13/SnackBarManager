using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace SnackBarManager.Models
{
    public class Finance
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Inform a description")] public string Description { get; set; }
        [Required(ErrorMessage = "Inform a value")] public double Value { get; set; }
        [Required(ErrorMessage = "Inform a date")] public DateTime OperationDate { get; set; }

        [Required(ErrorMessage = "Inform a category")]  public string CategoryId { get; set; }
        [ValidateNever] public Category Category { get; set; }

        [Required(ErrorMessage = "Inform a transaction")] public string TransactionId { get; set; }
        [ValidateNever] public Transaction Transaction { get; set; }

    }
}
