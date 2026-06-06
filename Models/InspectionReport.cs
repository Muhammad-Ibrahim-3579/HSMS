using HSMS.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HSMS.Models
{
    public class InspectionReport
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int InspectionId { get; set; }

        [Required]
        public int RequestId { get; set; }

        [Required]
        public int Inspector1Id { get; set; }

        [Required]
        public int Inspector2Id { get; set; }

        public DateTime InspectionDate { get; set; } = DateTime.UtcNow;

        public TimeSpan ArrivalTime { get; set; }

        public TimeSpan DepartureTime { get; set; }

        [Required]
        public string? ProblemFound { get; set; }

        public string Severity { get; set; } = "Minor";

        public string? Notes { get; set; }

        public bool PhotoAttached { get; set; } = false;

        [ForeignKey("RequestId")]
        public ServiceRequest? ServiceRequest { get; set; }

        [ForeignKey("Inspector1Id")]
        public Inspector? Inspector1 { get; set; }

        [ForeignKey("Inspector2Id")]
        public Inspector? Inspector2 { get; set; }
    }
}