using System.ComponentModel.DataAnnotations;
using System.Net.Mail;

namespace claims_systems_project.Models
{
    public class Claim
    {
        [Key]
        public int ClaimID { get; set; } 

        [Required]
        public string ContractID { get; set; } // FK

        [Required]
        public DateTime DateSubmitted { get; set; } = DateTime.Now;

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public string Status { get; set; } = "Draft"; // Draft, Submitted, Verified, Approved

        // Foreign Keys (linked to User)
        public string SubmittedBy { get; set; }
        public string VerifiedBy { get; set; }
        public string ApprovedBy { get; set; }

        // Navigation
        public Contract Contract { get; set; }
        public ICollection<ClaimLine> ClaimLines { get; set; }
        public ICollection<Attachment> Attachments { get; set; }
    }
}
