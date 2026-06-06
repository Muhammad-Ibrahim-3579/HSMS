
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HSMS.Models
{
    public class Procurement
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProcurementId { get; set; }

        [Required]
        public int QuotationId { get; set; }

        [Required]
        public string MaterialName { get; set; }

        public int Quantity { get; set; }

        public string? Unit { get; set; }

        public bool InStock { get; set; } = false;

        public bool PurchaseRequired { get; set; } = true;

        public decimal PurchaseCost { get; set; } = 0;

        public DateTime? ProcuredAt { get; set; }

        [ForeignKey("QuotationId")]
        public Quotation? Quotation { get; set; }
    }
}