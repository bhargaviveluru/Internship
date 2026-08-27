
 namespace EmployeeDirectory.Entities.Models
 {
    public class LocationDepartment
    {
        public int LocationDepartmentId { get; set; }
        public int LocationId { get; set; }
        public int DepartmentId { get; set; }
        public virtual Location? Location { get; set; } 
        public virtual Department? Department { get; set; }
        public DateTime CreatedAt { get; set; }
        public virtual ICollection<Role> Roles { get; set; }= new List<Role>();
    }
}

