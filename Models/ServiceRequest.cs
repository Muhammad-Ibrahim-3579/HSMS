
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HSMS.Models
{
    public class ServiceRequest
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RequestId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public string ProblemDescription { get; set; }

        public DateTime RequestDate { get; set; } = DateTime.UtcNow;

        public string Status { get; set; } = "Pending";

        public string Priority { get; set; } = "Normal";

        [ForeignKey("CustomerId")]
        public Customer? Customer { get; set; }

        [ForeignKey("CategoryId")]
        public ServiceCategory? Category { get; set; }
    }
}