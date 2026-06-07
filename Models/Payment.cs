
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HSMS.Models
{
    public class Payment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PaymentId { get; set; }

        [Required]
        public int JobId { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public string PaymentMethod { get; set; } = "Cash";

        public string PaymentStatus { get; set; } = "Pending";

        public DateTime? PaidAt { get; set; }

        public string? InvoiceNumber { get; set; }

        public int WarrantyDays { get; set; } = 30;

        [ForeignKey("JobId")]
        public JobReport? JobReport { get; set; }
    }
}