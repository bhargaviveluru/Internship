
 namespace EmployeeDirectory.Entities.Models
  {
        public class EmployeeRole
        {
            public int EmployeeRoleId { get; set; }
            public string EmployeeNumber { get; set; } = string.Empty;
            public int RoleId { get; set; }
           public virtual Employee? Employee { get; set; }
           public DateTime AssignedAt { get; set; }
           public virtual Role? Role { get; set; }
    }
  }

