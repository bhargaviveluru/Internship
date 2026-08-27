
namespace EmployeeDirectory.Entities.Models
{
    public class Project
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public virtual  ICollection<EmployeeProject> EmployeeProjects { get; set; }= new List<EmployeeProject>();

    }
}

