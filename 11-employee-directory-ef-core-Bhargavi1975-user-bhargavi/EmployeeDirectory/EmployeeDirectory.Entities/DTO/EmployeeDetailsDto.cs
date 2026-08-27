

namespace EmployeeDirectory.Entities.DTO
{
   public class EmployeeDetailsDto
    {
        public string EmployeeNumber { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public DateOnly DOB { get; set; }

        public string Email { get; set; } = string.Empty;

        public string MobileNumber { get; set; } = string.Empty;

        public DateOnly JoiningDate { get; set; }

        public string? ManagerID { get; set; }

        public string? Project { get; set; }

        public string Location { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        //public int LocationDepartmentId { get; set; }

        //public int DepartmentId { get; set; }

        //public int RoleId { get; set; }

        //public int ProjectId { get; set; }
    }
}

