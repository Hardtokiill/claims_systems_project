using System.ComponentModel.DataAnnotations;

namespace claims_systems_project.Models
{
    public class Attachment
    {
        [Key]
        public int AttachmentID { get; set; } 

        [Required]
        public string ClaimID { get; set; } // FK

        [Required]
        public string FileName { get; set; }

        [Required]
        public string FilePath { get; set; }

        public DateTime UploadDate { get; set; } = DateTime.Now;

        // Navigation
        public Claim Claim { get; set; }
    }
}
