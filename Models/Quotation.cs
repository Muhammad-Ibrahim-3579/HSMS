
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HSMS.Models
{
    public class Quotation
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int QuotationId { get; set; }

        [Required]
        public int InspectionId { get; set; }

        [Required]
        public decimal EstimatedCost { get; set; }

        public decimal EstimatedTimeHours { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? SentToCustomerAt { get; set; }

        public string CustomerApproval { get; set; } = "Pending";

        public DateTime? ApprovalTime { get; set; }

        public string? Notes { get; set; }

        [ForeignKey("InspectionId")]
        public InspectionReport? InspectionReport { get; set; }
    }
}