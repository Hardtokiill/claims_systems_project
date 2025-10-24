using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace claims_systems_project.Models
{
    public class Contract
    {
        [Key]
        public int ContractID { get; set; }

        [Required]
        public string UserID { get; set; }  // FK to User

        [Required]
        public string ContractTitle { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        // Navigation
        public User User { get; set; }
        public ICollection<Claim> Claims { get; set; }
    }
}
