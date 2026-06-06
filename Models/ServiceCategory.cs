
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace HSMS.Models
{
    public class ServiceCategory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CategoryId {  get; set; }

        [Required]
        public string CategoryName {  get; set; }
        public string? Description {  get; set; }
        public string InspectionTeamType {  get; set; }
    }
}
