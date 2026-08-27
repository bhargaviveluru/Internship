

namespace EmployeeDirectory.Entities.Models
{
    public class Employee
    {
        public string EmployeeNumber { get; set; } = string.Empty;   

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public DateOnly DOB { get; set; }
 
        public string Email { get; set; } = string.Empty;

        public string MobileNumber { get; set; } = string.Empty;

        public DateOnly JoiningDate { get; set; }
        public DateTime CreatedAt { get; set; }

        public string? ManagerId { get; set; }

        public virtual Employee? Manager { get; set; }

        public virtual ICollection<Employee> Subordinates { get; set; }= new List<Employee>();

        public virtual ICollection<EmployeeRole> EmployeeRoles { get; set; }= new List<EmployeeRole>();

        public virtual  ICollection<EmployeeProject> EmployeeProjects { get; set; }= new List<EmployeeProject>();
    }




}


