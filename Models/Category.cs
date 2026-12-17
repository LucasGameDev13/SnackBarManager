using System.ComponentModel.DataAnnotations;

namespace SnackBarManager.Models
{
    public class Category
    {
        public string CategoryId { get; set; }
        [Required(ErrorMessage = "Please inform a category")] public string  Name { get; set; }
    }
}
