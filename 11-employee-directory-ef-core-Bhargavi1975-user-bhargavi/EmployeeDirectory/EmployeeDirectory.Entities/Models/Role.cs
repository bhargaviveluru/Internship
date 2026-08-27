
namespace EmployeeDirectory.Entities.Models
{
    public class Role
    {
         public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
         public int LocationDepartmentId { get; set; }
        public virtual LocationDepartment LocationDepartment { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public virtual ICollection<EmployeeRole> EmployeeRoles { get; set; }= new List<EmployeeRole>();



    }
    }

