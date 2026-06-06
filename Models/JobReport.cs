
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HSMS.Models
{
    public class JobReport
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int JobId { get; set; }

        [Required]
        public int DispatchId { get; set; }

        public string? ProblemReported { get; set; }

        public string? RootCauseFound { get; set; }

        [Required]
        public string WorkDone { get; set; }

        public int TimeTakenMinutes { get; set; }

        public string QcMethod { get; set; } = "Function Test";

        public string QcResult { get; set; } = "Passed";

        public string? WorkerRemarks { get; set; }

        public DateTime CompletedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("DispatchId")]
        public Dispatch? Dispatch { get; set; }
    }
}