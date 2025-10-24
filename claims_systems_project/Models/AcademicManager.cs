namespace claims_systems_project.Models
{
    public class AcademicManager
    {
        public int ManagerID { get; set; }  // IDENTITY(1,1)
        public string Name { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }

        public ICollection<Claim> ApprovedClaims { get; set; }
    }
}
