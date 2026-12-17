using System.ComponentModel.DataAnnotations;

namespace SnackBarManager.Models
{
    public class Transaction
    {
        public string TransactionId { get; set; }
        [Required(ErrorMessage = "Please inform a transaction type")] public string TransactionType { get; set; }
    }
}
