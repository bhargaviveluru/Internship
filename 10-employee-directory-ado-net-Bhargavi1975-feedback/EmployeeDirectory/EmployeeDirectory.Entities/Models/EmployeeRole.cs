

 namespace EmployeeDirectory.Entities.Models
  {
        public class EmployeeRole
        {
            public int EmployeeRoleID { get; set; }
            public string EmployeeNumber { get; set; } = string.Empty;
            public int RoleID { get; set; }

            public DateTime Date { get; set; }
        }
  }

