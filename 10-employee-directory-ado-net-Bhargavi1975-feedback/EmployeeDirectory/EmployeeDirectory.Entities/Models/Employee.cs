

namespace EmployeeDirectory.Entities.Models
{
        public class Employee
        {
        public string EmployeeNumber { get; set; }= string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DOB { get; set; }
        public string Email { get; set; } = string.Empty;
        public string MobileNumber { get; set; } = string.Empty;
        public DateTime JoiningDate { get; set; }
        public string? ManagerID{ get; set; }

         
        }
}


