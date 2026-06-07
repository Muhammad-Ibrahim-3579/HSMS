using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
namespace HSMS.Models
{
    public class Customer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int   CustomerId { get; set; }

        [Required]
        public string? FullName { get; set; }
        [Required]
        public string? PhoneNumber {  get; set; }
        
        public string? WhatsappNumber { get; set; }
                  [Required]
            public string? Address { get; set; }

            public string? Area { get; set; }

            [Required]
            public string? City { get; set; }

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? Email { get; set; }
        public string? PasswordHash { get; set; }
    }
    }

