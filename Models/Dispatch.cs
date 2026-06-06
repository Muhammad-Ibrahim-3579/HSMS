
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HSMS.Models
{
    public class Dispatch
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DispatchId { get; set; }

        [Required]
        public int QuotationId { get; set; }

        [Required]
        public int Worker1Id { get; set; }

        [Required]
        public int Worker2Id { get; set; }

        public DateTime ScheduledDate { get; set; }

        public TimeSpan ScheduledTime { get; set; }

        public string DispatchStatus { get; set; } = "Scheduled";

        [ForeignKey("QuotationId")]
        public Quotation? Quotation { get; set; }

        [ForeignKey("Worker1Id")]
        public Worker? Worker1 { get; set; }

        [ForeignKey("Worker2Id")]
        public Worker? Worker2 { get; set; }
    }
}