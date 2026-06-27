using System.ComponentModel.DataAnnotations;

namespace invomanApp.Models
{
    public class StockTransaction
    {
        [Key]
        public int TransactionId { get; set; }

        [Required(ErrorMessage = "Product is required")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Transaction type is required")]
        [StringLength(20, ErrorMessage = "Transaction type cannot exceed 20 characters")]
        public string TransactionType { get; set; } = null!; // "In" or "Out"

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        [Required]
        public DateTime TransactionDate { get; set; }

        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
        public string Notes { get; set; } = string.Empty;

        // Navigation property
        public Product Product { get; set; } = null!;

        public StockTransaction()
        {
            TransactionDate = DateTime.Now;
        }
    }
}
