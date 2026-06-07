
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HSMS.Models
{
    public class FollowUp
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FollowUpId { get; set; }

        [Required]
        public int PaymentId { get; set; }

        public DateTime ScheduledAt { get; set; }

        public DateTime? ContactedAt { get; set; }

        public string CustomerSatisfaction { get; set; } = "Satisfied";

        public bool ComplaintRaised { get; set; } = false;

        public string? ComplaintDetails { get; set; }

        public bool Rebooked { get; set; } = false;

        [ForeignKey("PaymentId")]
        public Payment? Payment { get; set; }
    }
}