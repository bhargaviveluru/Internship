
    namespace EmployeeDirectory.Entities.Models
    {
        public class Department
        {
            public int DepartmentId { get; set; }
            public string DepartmentName { get; set; } = string.Empty;
            public DateTime CreatedAt { get; set; }
            public virtual ICollection<LocationDepartment> LocationDepartments { get; set; }= new List<LocationDepartment>();


    }
    }

