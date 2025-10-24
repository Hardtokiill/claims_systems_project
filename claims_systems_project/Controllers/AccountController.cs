using claims_systems_project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace claims_systems_project.Controllers
{
    public class AccountController : Controller
    {
        private readonly string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=ContractClaimsDB;Trusted_Connection=True;";

        [HttpPost]
        public IActionResult Register(RegisterView model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                if (model.Role == "Lecturer")
                {
                    SqlCommand cmd = new SqlCommand("INSERT INTO Lecturers (LecturerID, Name, Email, UserName, Password) VALUES (ID, Name, Email, UserName, Password)", con);
                    cmd.Parameters.AddWithValue("@ID", Guid.NewGuid().ToString());
                    cmd.Parameters.AddWithValue("@Name", model.FullName);
                    cmd.Parameters.AddWithValue("@Email", model.Email);
                    cmd.Parameters.AddWithValue("@UserName", model.Email);
                    cmd.Parameters.AddWithValue("@Password", model.Password);
                    cmd.ExecuteNonQuery();
                }
                else if (model.Role == "ProgrammeCoordinator")
                {
                    SqlCommand cmd = new SqlCommand("INSERT INTO ProgrammeCoordinators (CoordinatorID, Name, Email, UserName, Password) VALUES (ID, Name, Email, UserName, Password)", con);
                    cmd.Parameters.AddWithValue("@ID", Guid.NewGuid().ToString());
                    cmd.Parameters.AddWithValue("@Name", model.FullName);
                    cmd.Parameters.AddWithValue("@Email", model.Email);
                    cmd.Parameters.AddWithValue("@UserName", model.Email);
                    cmd.Parameters.AddWithValue("@Password", model.Password);
                    cmd.ExecuteNonQuery();
                }
                else if (model.Role == "AcademicManager")
                {
                    SqlCommand cmd = new SqlCommand("INSERT INTO AcademicManagers (ManagerID, Name, Email, UserName, Password) VALUES (ID, Name, Email, UserName, Password)", con);
                    cmd.Parameters.AddWithValue("@ID", Guid.NewGuid().ToString());
                    cmd.Parameters.AddWithValue("@Name", model.FullName);
                    cmd.Parameters.AddWithValue("@Email", model.Email);
                    cmd.Parameters.AddWithValue("@UserName", model.Email);
                    cmd.Parameters.AddWithValue("@Password", model.Password);
                    cmd.ExecuteNonQuery();
                }
            }

            TempData["SuccessMessage"] = "Registration successful! Please log in.";
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginView model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // Check if user exists in the Lecturer table
                string queryLecturer = "SELECT * FROM Lecturers WHERE Email=@Email AND Password=@Password";
                SqlCommand cmdLecturer = new SqlCommand(queryLecturer, con);
                cmdLecturer.Parameters.AddWithValue("@Email", model.Email);
                cmdLecturer.Parameters.AddWithValue("@Password", model.Password);

                var reader = cmdLecturer.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Close();
                    HttpContext.Session.SetString("UserRole", "Lecturer");
                    HttpContext.Session.SetString("UserEmail", model.Email);
                    return RedirectToAction("Dashboard", "Lecturer");
                }
                reader.Close();

                // Check if user exists in ProgrammeCoordinator table
                string queryCoordinator = "SELECT * FROM ProgrammeCoordinators WHERE Email=@Email AND Password=@Password";
                SqlCommand cmdCoordinator = new SqlCommand(queryCoordinator, con);
                cmdCoordinator.Parameters.AddWithValue("@Email", model.Email);
                cmdCoordinator.Parameters.AddWithValue("@Password", model.Password);

                reader = cmdCoordinator.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Close();
                    HttpContext.Session.SetString("UserRole", "ProgrammeCoordinator");
                    HttpContext.Session.SetString("UserEmail", model.Email);
                    return RedirectToAction("Dashboard", "Coordinator");
                }
                reader.Close();

                // Check if user exists in AcademicManager table
                string queryManager = "SELECT * FROM AcademicManagers WHERE Email=@Email AND Password=@Password";
                SqlCommand cmdManager = new SqlCommand(queryManager, con);
                cmdManager.Parameters.AddWithValue("@Email", model.Email);
                cmdManager.Parameters.AddWithValue("@Password", model.Password);

                reader = cmdManager.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Close();
                    HttpContext.Session.SetString("UserRole", "AcademicManager");
                    HttpContext.Session.SetString("UserEmail", model.Email);
                    return RedirectToAction("Dashboard", "Manager");
                }
                reader.Close();

                // If user not found in any table
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(model);
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
