
namespace EmployeeDirectory.Entities.Models
{
       public class EmployeeProject
       {
        public int EmployeeProjectId { get; set; }

        public string EmployeeNumber { get; set; } = string.Empty;
        public int ProjectId { get; set; }
        public virtual Employee? Employee { get; set; }
        public DateTime AssignedAt { get; set; }
        public virtual Project? Project { get; set; } 


    }
}

