namespace claims_systems_project.Models
{
    public class Lecturer
    {
        public int LecturerID { get; set; }  
        public string Name { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }

        public ICollection<Claim> Claims { get; set; }
    }
}
