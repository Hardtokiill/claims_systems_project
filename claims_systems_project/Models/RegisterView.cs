using System.ComponentModel.DataAnnotations;
using Microsoft.Data.SqlClient;


namespace claims_systems_project.Models
{
    public class RegisterView
    {
        [Required]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; } // Lecturer, Coordinator, Manager
    }
}

