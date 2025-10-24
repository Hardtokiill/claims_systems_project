using System.ComponentModel.DataAnnotations;

namespace claims_systems_project.Models
{
    public class ClaimLine
    {
        [Key]
        public int ClaimLineID { get; set; } 

        [Required]
        public int ClaimID { get; set; }  // FK to Claim

        [Required]
        public DateTime DateWorked { get; set; }

        [Required]
        public decimal HoursWorked { get; set; }

        [Required]
        public decimal RatePerHour { get; set; }

        public decimal Total => HoursWorked * RatePerHour;

        // Navigation
        public Claim Claim { get; set; }
    }
}
