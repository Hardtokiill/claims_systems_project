namespace claims_systems_project.Models
{
    public class ProgrammeCoordinator
    {
        public int CoordinatorID { get; set; }  // IDENTITY(1,1)
        public string Name { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }

        public ICollection<Claim> VerifiedClaims { get; set; }
       

    }
}
